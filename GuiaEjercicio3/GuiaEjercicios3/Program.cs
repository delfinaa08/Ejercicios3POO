using GuiaEjercicios3;
//Instanciacion de objetos
Cuenta cuenta1 = new Cuenta("Pedro", 500);
cuenta1.Depositar (200);
cuenta1.Retirar (900);

Console.WriteLine(cuenta1.Saldo);

Cuenta cuenta2 = new Cuenta("Luis", 1000);
cuenta2.Retirar(200);

Console.WriteLine (cuenta2.Saldo);