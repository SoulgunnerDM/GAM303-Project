// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class GAM303Project : ModuleRules
{
	public GAM303Project(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"GAM303Project",
			"GAM303Project/Variant_Platforming",
			"GAM303Project/Variant_Platforming/Animation",
			"GAM303Project/Variant_Combat",
			"GAM303Project/Variant_Combat/AI",
			"GAM303Project/Variant_Combat/Animation",
			"GAM303Project/Variant_Combat/Gameplay",
			"GAM303Project/Variant_Combat/Interfaces",
			"GAM303Project/Variant_Combat/UI",
			"GAM303Project/Variant_SideScrolling",
			"GAM303Project/Variant_SideScrolling/AI",
			"GAM303Project/Variant_SideScrolling/Gameplay",
			"GAM303Project/Variant_SideScrolling/Interfaces",
			"GAM303Project/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
