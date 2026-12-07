using System.ComponentModel;
using System.Runtime.InteropServices;

namespace SchankwirtUI
{

    static class PublicVariables
    {
        //Titles
        public static readonly string _titleHome = "Home";
        public static readonly string _titleCommands = "Commands";
        public static readonly string _titleRoles = "Roles";
        public static readonly string _titleLicense = "License";
        
            
        //Page Titles (Tabs)
       private static readonly string _Pagetitle = "Schankwirt";
       public static readonly string _PagetitleHome = string.Concat(_titleHome, string.Concat(" - ", _Pagetitle));
       public static readonly string _PagetitleCommands = string.Concat(_titleCommands, string.Concat(" - ", _Pagetitle));
       public static readonly string _PagetitleRoles = string.Concat(_titleRoles, string.Concat(" - ", _Pagetitle));
       public static readonly string _PagetitleLicense = string.Concat(_titleLicense, string.Concat(" - ", _Pagetitle));
       //Template
       public static readonly string _PagetitleTemplate = string.Concat("Template -", _Pagetitle);
       

        
       //Links 
       public static readonly string _githubLink = "https://github.com/the-boar-de/SchankwirtUI";
        
       
       //Roles Sections
       public static readonly string _PageDescription = "This Page is for setting up The Roles that can be crated";

        public static readonly string[] _PermissionGroupName= {
            "Empty",
            "General",
            "Membership",
            "Text Channel",
            "Voice Channel",
            "Apps Permissions",
            "Stage Channel Permissions",
            "Event Permisions",
            "Advanced Permissions",
        };
       public static readonly string[] _PermissionName= {
           "Empty",
           // General
           "View Channels",
           "Manage Channels",
           "Create Expressions",
           "Manage Expressions",
           "View Audit Log",
           "View Server Insights",
           "Manage Webhooks",
           "ManageServer",
           //Membership
           "Create Invite",
           "Change Nickname",
           "Manage Nicknames",
           "Kick, Approve and Reject Members",
           "Ban Memebers",
           "TimeoutMembers",
           //Text Channel
           "Send Messages and Create Posts",
           "Send Messages in Threads and Posts",
           "Create Public Threads",
           "Create Private Threads",
           "EmbedLinks",
           "Attach Files",
           "Add Reactions",
           "Use External Emoji",
           "Use External Stickers",
           " Mention @everyone, @here and All Roles",
           "Manage Messages",
           "Pin Messages",
           "Bypass Slowmode",
           "Manage Threads and Posts",
           "Read Message History",
           "Send Text-to-Speech Messages",
           "Send Voice Messages",
           "Create Polls",
           //Voice Channel
           "Connect",
           "Speak",
           "Video",
           "Use Soundboard",
           "Use External Sounds",
           "Use Voice Activity",
           "Priority Speaker",
           "Mute Memeber",
           "Deafen Memebers",
           "Move Memebers",
           "Set Voice Channel Status",
           // Apps Permissions
           "Use Application Commands",
           "Use Activities",
           "Use External Apps",
           //Stage Channel Permissions
           "Request to Speak",
           //Event Permisions
           "Create Events",
           "Manag Events",
           //Advanced Permissions
           "Administrator"
       };



    }
}
