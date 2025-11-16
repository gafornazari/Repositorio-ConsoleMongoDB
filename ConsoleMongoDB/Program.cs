using MongoDB.Driver;

var client = new MongoClient("mongodb+srv://giovannafornazari_db_user:kytOVWWJRn766LdD@interacaomongo.34dtggc.mongodb.net/");

var database = client.GetDatabase("InterAcao"); 

var collection = database.GetCollection<User>("Usuarios");

//var usuario = new User("Felipe", "123@mudar");

////inserindo o usuario na collection
//collection.InsertOne(usuario);

//var usuariosNovos = await collection.FindAsync(u => u.IsActive == true).Result.ToListAsync();

//var usuarioNovo = new List<User>();

//usuarioNovo.Add(new User("Rebeca", "321@mudar"));
//usuarioNovo.Add(new User("Kaua", "456@mudar"));
//usuarioNovo.Add(new User("Giovanna", "654@mudar"));

//collection.InsertMany(usuarioNovo);

//var usuarios = collection.Find(_ => true).ToList();//traz todos os usuarios

foreach (var user in await collection.FindAsync(u => u.IsActive == true).Result.ToListAsync())
{
    Console.WriteLine(user);
    Console.WriteLine("---------------------------");
}

//var usuario = collection.Find(u => u.Login == "Maria").FirstOrDefault(); //traz o primeiro usuario com o login Maria
////var usuario = collection.Find(u => u.Login == "Maria").ToList(); //traz todos os usuarios com o login Maria

//Console.WriteLine(usuario);

//var usu = collection.Find(u => u.Id == "691739d2db6ab122a1468afa").FirstOrDefault();
//Console.WriteLine($"Chegou do banco assim: \n {usuario}");
//usu.Password = "novaSenha@mudar"; // troca em memoria

//collection.ReplaceOne(u => u.Id == usu.Id, usu); //atualiza no banco

//Console.WriteLine(collection.Find(u => u.Id == "691739d2db6ab122a1468afa").FirstOrDefault());

//collection.UpdateOne(
//    u => u.Id == "691739d2db6ab122a1468afa",
//    Builders<User>.Update.Set(u => u.Password, "senha@12345")
//);

collection.DeleteOne(u => u.Id == "691739d2db6ab122a1468afa");
