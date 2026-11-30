namespace VeterinaryApp.Data.Helpers
{
    public static class GenderHelper
    {
        public static string GetName(Gender gender) => gender.ToString() switch
        {
            "Male" => "Самец",
            "Female" => "Самка",
            _ => gender.ToString()
        };
    }
}
