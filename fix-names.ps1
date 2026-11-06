$ErrorActionPreference = "Stop"
$pattern = '(?<![\w$])(?:\w+\$)?<>[\w$]+'
$evaluator = [System.Text.RegularExpressions.MatchEvaluator]{ param($m) $m.Value.Replace('<>', '__').Replace('$', '_') }
$utf8Bom = New-Object System.Text.UTF8Encoding($true)
$changed = 0
Get-ChildItem -Path $PSScriptRoot -Recurse -Filter *.cs -File | Where-Object { $_.FullName -notmatch "\\(bin|obj)\\" } | ForEach-Object {
    $text = [IO.File]::ReadAllText($_.FullName)
    $fixed = [regex]::Replace($text, $pattern, $evaluator)
    if ($fixed -ne $text) {
        [IO.File]::WriteAllText($_.FullName, $fixed, $utf8Bom)
        $changed++
        Write-Host $_.Name
    }
}
Write-Host "Changed $changed files"
