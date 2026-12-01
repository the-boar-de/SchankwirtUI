/* Data Interface struct to the server
*/


namespace Interface
{
    
public struct DataStruct
{
    // command id
    int id;
    // command name
    string name;
    // additional name
    string additional_name;
    
}
public struct checkboxstruct
{
    public bool? value { get; set; } 
    public string Checkboxname{ get; set; } 
    
    public int buttonid { get; set; }
}
}
