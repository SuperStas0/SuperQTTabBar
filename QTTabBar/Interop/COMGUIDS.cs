using System;

namespace QTTabBarLib.Interop
{
	static class COMGUIDS
	{
		public static readonly Guid IID_IUnknown = new Guid("00000000-0000-0000-C000-000000000046");

		public static readonly Guid IID_IWebBrowserApp = new Guid("0002DF05-0000-0000-C000-000000000046");

		public static readonly Guid SID_SWebBrowserApp = COMGUIDS.IID_IWebBrowserApp;

		public static readonly Guid IID_IShellBrowser = new Guid("000214E2-0000-0000-C000-000000000046");

		public static readonly Guid SID_SShellBrowser = COMGUIDS.IID_IShellBrowser;

		public static readonly Guid IID_IShellFolder = new Guid("000214E6-0000-0000-C000-000000000046");

		public static readonly Guid IID_IDataObject = new Guid("0000010e-0000-0000-C000-000000000046");

		public static readonly Guid IID_IContextMenu = new Guid("000214e4-0000-0000-c000-000000000046");

		public static readonly Guid IID_IPersistFolder2 = new Guid("1AC3D9F0-175C-11d1-95BE-00609797EA4F");

		public static readonly Guid CGID_DeskBand = new Guid("EB0FE172-1A3A-11D0-89B3-00A0C90A90AC");

		public static readonly Guid IID_IEnumIDList = new Guid("000214F2-0000-0000-C000-000000000046");

		public static readonly Guid IID_ITaskbarList = new Guid("56FDF342-FD6D-11d0-958A-006097C9A090");

		public static readonly Guid CLSID_TaskbarList = new Guid("56FDF344-FD6D-11d0-958A-006097C9A090");

		public static readonly Guid IID_IQueryInfo = new Guid("00021500-0000-0000-c000-000000000046");

		public static readonly Guid IID_IDropTarget = new Guid("00000122-0000-0000-C000-000000000046");

		public static readonly Guid CLSID_ShellLink = new Guid("00021401-0000-0000-C000-000000000046");

		public static readonly Guid IID_IShellLink = new Guid("000214F9-0000-0000-C000-000000000046");

		public static readonly Guid CLSID_LocalThumbnailCache = new Guid("50EF4544-AC9F-4A8E-B21B-8A26180DB13F");

		public static readonly Guid IID_IThumbnailCache = new Guid("F676C15D-596A-4ce2-8234-33996F445DB1");

		public static readonly Guid IID_IExtractIcon = new Guid("000214fa-0000-0000-c000-000000000046");

		public static readonly Guid IID_IImageList = new Guid("46EB5926-582E-4017-9FDF-E8998DAA0950");

		public static readonly Guid IID_IStream = new Guid("0000000c-0000-0000-C000-000000000046");

		public static readonly Guid BHID_SFUIObject = new Guid("3981e225-f559-11d3-8e3a-00c04f6837d5");

		public static readonly Guid IID_ITrayDeskBand = new Guid("6D67E846-5B9C-4db8-9CBC-DDE12F4254F1");

		public static readonly Guid CLSID_TrayDeskBand = new Guid("E6442437-6C68-4f52-94DD-2CFED267EFB9");

		public static readonly Guid IID_IFileOpenDialog = new Guid("d57c7288-d4ad-4768-be02-9d969532d960");

		public static readonly Guid CLSID_FileOpenDialog = new Guid("DC1C5A9C-E88A-4dde-A5A1-60F82A20AEF7");

		public static readonly Guid BHID_DataObject = new Guid("B8C0BD9F-ED24-455c-83E6-D5390C4FE8C4");

		public static readonly Guid IID_IShellLibrary = new Guid("11a66efa-382e-451a-9234-1e0e12ef3085");

		public static readonly Guid CLSID_ShellLibrary = new Guid("d9b3211d-e57f-4426-aaef-30a806add397");

		public static readonly Guid IID_IShellItemArray = new Guid("b63ea76d-1f85-456f-a19c-48159efa858b");

		public static readonly Guid IID_IPropertyStore = new Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99");

		public static readonly Guid CLSID_CMultiLanguage = new Guid("275c23e2-3747-11d0-9fea-00aa003f8646");

		public static readonly Guid IID_IMultiLanguage2 = new Guid("DCCFC164-2B38-11d2-B7EC-00C04F8F5D9A");

		public static readonly Guid IID_IFileOperation = new Guid("947aab5f-0a5c-4c13-b4d6-4bf7836fc9f8");

		public static readonly Guid CLSID_FileOperation = new Guid("3ad05575-8857-4850-9277-11b85bdb8e09");

		public static readonly Guid IID_IShellItem = new Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe");

		public static readonly Guid IID_IDeskBand = new Guid("EB0FE172-1A3A-11D0-89B3-00A0C90A90AC");

		public static readonly Guid IID_IMenuBand = new Guid("568804CD-CBD7-11d0-9816-00C04FD91972");

		public static readonly Guid IID_IVisualProperties = new Guid("e693cf68-d967-4112-8763-99172aee5e5a");

		public static readonly Guid IID_IPropertyDescription = new Guid("6F79D558-3E96-4549-A1D1-7D75D2288814");

		public static readonly Guid IID_IThumbnailProvider = new Guid("e357fccd-a995-4576-b01f-234630154e96");

		public static readonly Guid IID_IVirtualDesktopManager = new Guid("a5cd92ff-29be-454c-8d04-d82879fb3f1b");

		public static readonly Guid CLSID_VirtualDesktopManager = new Guid("aa509086-5ca9-4c25-8f95-589d3c07b48a");

		public static readonly Guid IID_IExplorerPaneVisibility = new Guid("e07010ec-bc17-44c0-97b0-46c7c95b9edc");

		public static readonly Guid IID_ICommDlgBrowser = new Guid("000214F1-0000-0000-C000-000000000046");

		public static readonly Guid IID_ICommDlgBrowser2 = new Guid("10339516-2894-11d2-9039-00C04F8EEB3E");

		public static readonly Guid IID_ICommDlgBrowser3 = new Guid("c8ad25a1-3294-41ee-8165-71174bd01c57");

		public static readonly Guid IID_IFolderView2 = new Guid("1af3a467-214f-4298-908e-06b03e0b39f9");

		public static readonly Guid IID_IDispatch = new Guid("00020400-0000-0000-C000-000000000046");

		public static readonly Guid DIID_DShellFolderViewEvents = new Guid("62112AA2-EBE4-11cf-A5FB-0020AFE7292D");

		public static readonly Guid IID_ISearchFolderItemFactory = new Guid("a0ffbc28-5482-4366-be27-3e81e78e06c2");

		public static readonly Guid CLSID_SearchFolderItemFactory = new Guid("14010e02-bbbd-41f0-88e3-eda371216584");

		public static readonly Guid IID_IQueryParserManager = new Guid("A879E3C4-AF77-44fb-8F37-EBD1487CF920");

		public static readonly Guid CLSID_QueryParserManager = new Guid("5088B39A-29B4-4d9d-8245-4EE289222F66");

		public static readonly Guid IID_IQueryParser = new Guid("2EBDEE67-3505-43f8-9946-EA44ABC8E5B0");

		public static readonly Guid FOLDERID_UsersLibraries = new Guid("A302545D-DEFF-464b-ABE8-61C8648D939B");

		public static readonly Guid FOLDERID_Documents = new Guid("FDD39AD0-238F-46AF-ADB4-6C85480369C7");

		public static readonly Guid FOLDERID_ComputerFolder = new Guid("0AC0837C-BBF8-452A-850D-79D08E667CA7");

		public static readonly Guid FOLDERID_SearchHome = new Guid("190337d1-b8ca-4121-a639-6d472d16972a");

		public static readonly Guid FOLDERID_RecycleBinFolder = new Guid("B7534046-3ECB-4C18-BE4E-64CD4CB7D6AC");

		public static readonly Guid FOLDERID_Desktop = new Guid("B4BFCC3A-DB2C-424C-B029-7FE99A87C641");

		public static readonly Guid FOLDERID_Downloads = new Guid("374DE290-123F-4565-9164-39C4925E467B");

		public static readonly Guid FOLDERTYPEID_Pictures = new Guid("b3690e58-e961-423b-b687-386ebfd83239");

		public static readonly Guid FOLDERTYPEID_Music = new Guid("94d6ddcc-4a68-4175-a374-bd584a510b78");

		public static readonly Guid FOLDERTYPEID_Videos = new Guid("5fa96407-7e77-483c-ac93-691d05850de8");

		public static readonly Guid FMTID_AppUserModel_ID = new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3");

		public static readonly Guid FMTID_ShellDetails = new Guid("28636AA6-953D-11D2-B5D6-00C04FD918D0");

		public const string CATID_InfoBand = "{00021493-0000-0000-C000-000000000046}";

		public const string CATID_CommBand = "{00021494-0000-0000-C000-000000000046}";
	}
}
