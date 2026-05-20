// See https://aka.ms/new-console-template for more information
List<Usuario> usuarios = new List<Usuario>();

while (true){
Console.WriteLine("Digite um numero de 1 a 4");
Console.WriteLine("Opcçção 1 - Cadastrar usuário");
Console.WriteLine("Opcçção 2 - Listar usuários");
Console.WriteLine("Opcçção 3 - Excluir usuário");
Console.WriteLine("Opcçção 4 - Sair");
int opc = int.Parse(Console.ReadLine());



switch (opc)
{
    case 1:
        Console.WriteLine("Você Escolheu Cadastrar Usuario");
        Console.WriteLine("Digite o nome");
        var nome = Console.ReadLine();
        Console.WriteLine("Digite Sua senha: ");
        var pass = Console.ReadLine();
        Usuario usuario = new Usuario();
        usuario.Nome = nome;
        usuario.Senha = pass;

        usuarios.Add(usuario);

        break;

    case 2:
        Console.WriteLine("Você Escolheu Listar Usuários");
        foreach(Usuario user in usuarios)
            {
                Console.WriteLine($"Usuario nome {user.Nome} e a senha {user.Senha}");
            }
        break;

    case 3:
        Console.WriteLine("Você Escolheu Excluir usuário");
        break;

    case 4:
        Console.WriteLine("Você Escolheu Sair");
        break;

    default:
        Console.WriteLine("ERRO!! NÃO EXISTE ESSA OPCÇÃO");
        break;

}
}