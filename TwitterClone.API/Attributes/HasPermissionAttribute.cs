using Microsoft.AspNetCore.Authorization;

namespace TwitterClone.API.Attributes
{
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        // [HasPermission("users.read")] means "the token must contain this permission".
        public HasPermissionAttribute(string permission)
        {
            // Points at the policy with the same name that Program.cs registers.
            Policy = permission;
        }
    }
}
