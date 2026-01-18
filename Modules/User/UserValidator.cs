using FarmStore.Modules.Shared;
using FarmStore.Modules.Shared.Exceptions;
using FarmStore.Modules.User.Entities;

namespace FarmStore.Modules.User;

public static class UserValidator
{
    // push all errors to dictionary to have the details
    // return the valid/invalid result
    public static void Validate(UserEntity user)
    {
        if (!ValidationUtils.IsValidEmail(user.Email))
            throw new InvalidEmailException();

        if (!ValidationUtils.IsValidPassword(user.Password))
            throw new PasswordTooShortException();
    }
}