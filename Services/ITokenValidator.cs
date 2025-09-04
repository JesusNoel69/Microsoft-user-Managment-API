namespace UserManagementAPI.Services
{
    public interface ITokenValidator
    {
        bool Validate(string token);
    }
}
