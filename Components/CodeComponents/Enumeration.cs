public enum RolePermission
{
        Empty,
    // General
        ViewChannels,
        ManageChannels,
        CreateExpressions,
        ManageExpressions,
        ViewAuditLog,
        ViewServerInsights,
        ManageWebhooks,
        ManageServer,
    //Membership
        CreateInvite,
        ChangeNickname,
        ManagerNicknames,
        KickApproveandRejectMembers,
        BanMemebers,
        TimeoutMembers,
     //Text Channel
       SendMessagesandCreatePosts,
       SendMessagesinThreadsandPosts,
       CreatePublicThreads,
       CreatePrivateThreads,
       EmbedLinks,
       AttachFiles,
       AddReactions,
       UseExternalEmoji,
       UseExternalStickers,
       MentionRoles,
       ManageMessages,
       PinMessages,
       BypassSlowmode,
       ManageThreadsandPosts,
       ReadMessageHistory,
       SendTextToSpeechMessages,
       SendVoiceMessages,
       CreatePolls,
     //Voice Channel
       Connect,
       Speak,
       Video,
       UseSoundboard,
       UseExternalSounds,
       UseVoiceActivity,
       PrioritySpeaker,
       MuteMemeber,
       DeafenMemebers,
       MoveMemebers,
       SetVoiceChannelStatus,
    // Apps Permissions
        UseApplicationCommands,
        UseActivities,
        UseExternalApps,
     //Stage Channel Permissions
        RequestToSpeak,
     //Event Permisions
        CreateEvents,
        ManagEvents,
      //Advanced Permissions
        Administrator
}
public enum PermissionGroups
{
    Empty,
    General,
    Membership,
    TextChannel,
    VoiceChannel,
    AppPermissions,
    StageChannelPermissions,
    EventPermissions,
    AdvancedPermissionm,
}