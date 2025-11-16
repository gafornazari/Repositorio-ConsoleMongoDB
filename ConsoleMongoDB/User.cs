using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
public class User
{
    public User()
    {
    }

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
    
    [BsonRepresentation(BsonType.DateTime)]
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }

    public User(string login, string password)
    {
        Login = login;
        Password = password;
        CreatedAt = DateTime.Now;
        IsActive = true;
    }

    public override string ToString()
    {
        return $"Id: {Id}\nLogin: {Login}\nSenha: {Password}\nData de Criação: {CreatedAt}\nAtivo: {IsActive}";
    }
}