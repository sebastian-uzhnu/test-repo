using FarmStore.Modules.Shared;
using FarmStore.Modules.User.Entities;

namespace FarmStore.Modules.User;

public class UserService
{
    private readonly CsvFileRepository<UserEntity> _userRepository =
        new(
            DatabaseConfig.UsersFilePath,
            UserCsvParser.Parse
        );

    public List<UserEntity> GetAll()
    {
        return _userRepository.GetAll();
    }

    public UserEntity? GetByEmail(string email)
    {
        return _userRepository.GetOneBy("Email", email);
    }

    public UserEntity Create(UserEntity user)
    {
        _userRepository.Create(user.ToCsv());

        // TODO: return new user, not the one from parameters
        return user;
    }

    public bool Delete(int id)
    {
        return _userRepository.DeleteById(id);
    }
}