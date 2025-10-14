using BancoDigital.Application.Services;

Console.WriteLine("Hello, World!");
var contaService = new CriarContaService();
var menu = new Menu(contaService);
menu.MenuPrincipal();
