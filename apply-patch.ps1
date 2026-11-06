param(
    [string]$KeySource = "C:\Windows\Microsoft.NET\assembly\GAC_MSIL\QTTabBar\v4.0_1.0.0.0__78a0cde69b47ca25\QTTabBar.dll"
)

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
$patch = Join-Path $root "patch"
$utf8Bom = New-Object System.Text.UTF8Encoding($true)

function Read-Source($path) {
    return [IO.File]::ReadAllText($path)
}

function Write-Source($path, $text) {
    [IO.File]::WriteAllText($path, $text, $utf8Bom)
}

function Convert-Newlines($text, $newline) {
    return ($text -replace "`r?`n", $newline)
}

function Find-Single($filter) {
    $found = @(Get-ChildItem -Path $root -Recurse -Filter $filter -File | Where-Object { $_.FullName -notmatch "\\(bin|obj|patch)\\" })
    if ($found.Count -ne 1) {
        throw "Expected exactly one $filter under $root, found $($found.Count)"
    }
    return $found[0]
}

$control = Find-Single "QTabControl.cs"
$project = Find-Single "*.csproj"

Copy-Item (Join-Path $patch "TabColorRules.cs") (Join-Path $control.DirectoryName "TabColorRules.cs") -Force
Write-Host "Copied TabColorRules.cs"

$text = Read-Source $control.FullName
$newline = "`n"
if ($text.Contains("`r`n")) {
    $newline = "`r`n"
}

if ($text.Contains("TabColorRules.GetColor")) {
    Write-Host "DrawTab already patched"
}
else {
    $matches1 = [regex]::Matches($text, "flag3 = \(Config\.Get\(Scts\.TabGroupColor\) < 2\);\r?\n[ \t]*\}")
    if ($matches1.Count -ne 1) {
        throw "DrawTab anchor found $($matches1.Count) times, expected 1"
    }
    $snippet = Convert-Newlines (Read-Source (Join-Path $patch "DrawTab.snippet.txt")) $newline
    $at = $matches1[0].Index + $matches1[0].Length
    $text = $text.Insert($at, $newline + $snippet.TrimEnd("`r", "`n"))
    Write-Host "Patched DrawTab"
}

if ($text.Contains("TabColorRulesForm.ShowEditor")) {
    Write-Host "OnMouseDown already patched"
}
else {
    $matches2 = [regex]::Matches($text, "protected override void OnMouseDown\(MouseEventArgs e\)\r?\n[ \t]*\{\r?\n")
    if ($matches2.Count -ne 1) {
        throw "OnMouseDown anchor found $($matches2.Count) times, expected 1"
    }
    $snippet = Convert-Newlines (Read-Source (Join-Path $patch "OnMouseDown.snippet.txt")) $newline
    $at = $matches2[0].Index + $matches2[0].Length
    $text = $text.Insert($at, $snippet)
    Write-Host "Patched OnMouseDown"
}

Write-Source $control.FullName $text

$pubPath = Join-Path $project.DirectoryName "QTTabBar.pub"
if (!(Test-Path $KeySource)) {
    throw "Key source not found: $KeySource (pass -KeySource with the path to any QTTabBar.dll)"
}
$key = [Reflection.AssemblyName]::GetAssemblyName($KeySource).GetPublicKey()
if ($key.Length -eq 0) {
    throw "No public key in $KeySource"
}
[IO.File]::WriteAllBytes($pubPath, $key)
Write-Host "Wrote $pubPath"

$proj = Read-Source $project.FullName
if ($proj.Contains("AssemblyOriginatorKeyFile")) {
    Write-Host "csproj already configured"
}
else {
    $pn = [regex]::Match($proj, "<PropertyGroup[^>]*>")
    if (!$pn.Success) {
        throw "No PropertyGroup in $($project.Name)"
    }
    $pnl = "`n"
    if ($proj.Contains("`r`n")) {
        $pnl = "`r`n"
    }
    $props = @(
        "    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>",
        "    <LangVersion>latest</LangVersion>",
        "    <SignAssembly>true</SignAssembly>",
        "    <DelaySign>true</DelaySign>",
        "    <AssemblyOriginatorKeyFile>QTTabBar.pub</AssemblyOriginatorKeyFile>"
    ) -join $pnl
    $proj = $proj.Insert($pn.Index + $pn.Length, $pnl + $props)
    if ($proj -match "<Project\s+Sdk=" -and !$proj.Contains("Microsoft.NETFramework.ReferenceAssemblies")) {
        $refs = @(
            "  <ItemGroup>",
            "    <PackageReference Include=`"Microsoft.NETFramework.ReferenceAssemblies`" Version=`"1.0.3`" PrivateAssets=`"all`" />",
            "  </ItemGroup>"
        ) -join $pnl
        $proj = $proj -replace "</Project>\s*$", ($refs + $pnl + "</Project>" + $pnl)
    }
    Write-Source $project.FullName $proj
    Write-Host "Updated $($project.Name)"
}

$proj = Read-Source $project.FullName
if ($proj.Contains("TabColorRules.cs")) {
    Write-Host "TabColorRules.cs already in csproj"
}
else {
    $items = [regex]::Matches($proj, '(?m)^([ \t]*)<Compile Include="[^"]+" />')
    if ($items.Count -gt 0) {
        $last = $items[$items.Count - 1]
        $cnl = "`n"
        if ($proj.Contains("`r`n")) {
            $cnl = "`r`n"
        }
        $proj = $proj.Insert($last.Index + $last.Length, $cnl + $last.Groups[1].Value + '<Compile Include="TabColorRules.cs" />')
        Write-Source $project.FullName $proj
        Write-Host "Added TabColorRules.cs to csproj"
    }
}

Write-Host "Done. Run build.bat"
