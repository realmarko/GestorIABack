namespace GestorIA.Api.Auth;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Gestor = "Gestor";
    public const string Lector = "Lector";

    public const string Escritura = Admin + "," + Gestor;
}
