using System;

namespace QTTabBarLib
{
	enum ErrorKind
	{
		UnknownGroupName,
		InvalidGroupMember,
		EmptyGroup,
		EmptyGroupFile,
		GroupNotProcessed,
		DeadLink,
		FileNotFound,
		PluginException,
		InvalidLanguageXMLFile,
		InvalidButtonSkinImage,
		AppTokensNotReplaced,
		ConfigSerialization,
		ConfigDeserialization,
		ConfigDeserializationConfig,
		ConfigDeserializationGroup,
		ConfigDeserializationAppLauncher,
		ConfigDeserializationViewColor,
		ConfigDeserializationPlugin,
		ConfigDeserializationCommandBar,
		ConfigDeserializationEvent,
		EnableShellExecuteHooksNotFound,
		CommandItemException,
		CreatingCommandButtonTakesTooMuchTime,
		ForbiddenCommandDuplication,
		ThirdPartyPluginNotAllowed
	}
}
