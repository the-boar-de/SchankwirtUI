using Interface;

namespace SchankwirtUI.Functions
{

    public static class Functions
    {
        
        // Get the ID whnen the checkbox ist selected
        static int GetCheckBoxState(checkboxstruct checkbox) => checkbox.value switch
        {
            true => checkbox.PermissionID,
            _ => 0

        };

    }
    
}