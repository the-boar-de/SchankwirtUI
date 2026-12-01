using Interface;

namespace SchankwirtUI.Functions
{

    public static class Functions
    {
        public static int GetCheckBoxState(checkboxstruct checkbox)
        {
            int result = 0;
            switch (checkbox.value)
            {
                //checkbox is selected
                case true:
                    result = checkbox.buttonid;
                    break;
                //checkbox is deselected
                case false: 
                    result = 0;
                    break;
            }
            //return result
            return result;
        }

        static int testmethod(checkboxstruct checkbox) => checkbox.value switch
        {
            true => checkbox.buttonid,
            _ => 0

        };

    }
    
}