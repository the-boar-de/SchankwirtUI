using System.ComponentModel;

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
       public static readonly string _RoleGeneral = "General Category Permissions";
       public static readonly string _Membership = "Membership Permissions";
       public static readonly string TextChannel = "Text Channel Permissions";
       public static readonly string _VoiceChannel = "Voice Channel Permissions";

    }
}