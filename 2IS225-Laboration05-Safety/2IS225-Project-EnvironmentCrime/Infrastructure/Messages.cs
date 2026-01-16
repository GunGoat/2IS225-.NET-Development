namespace _2IS225_Project_EnvironmentCrime.Infrastructure;


public static class Messages
{
    // Generic
    public const string GenericError = "Ett fel uppstod vid behandlingen av din begäran. Försök igen senare.";

    // Errand
    public const string ErrandDbSaveFailed = "Det gick inte att lägga till ärendet i databasen.";
    public static string ErrandNotFound(int id) => $"Ärende med ID '{id}' kunde inte hittas.";
    public static string DepartmentNotAllowed(string id) => $"Avdelning med ID '{id}' kan inte tilldelas ärendet.";
    public static string StatusNotAllowed(string id) => $"Status med ID '{id}' kan inte tilldelas ärendet.";
    public static string EmployeeNotAllowed(string id) => $"Anställd med ID '{id}' kan inte tilldelas ärendet.";

    // Sample
    public const string SampleUploadFailed = "Uppladdning av prov misslyckades.";
    public const string SampleDbSaveFailed = "Det gick inte att lägga till provet i databasen.";

    // Picture
    public const string ImageUploadFailed = "Uppladdning av bild misslyckades. Tillåtna format: .jpg, .jpeg, .png, .gif, .bmp.";
    public const string ImageDbSaveFailed = "Det gick inte att lägga till bilden i databasen.";
}
