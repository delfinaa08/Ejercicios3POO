using GuiaEjercicio6;

CalculadoraPasos usuario1 = new CalculadoraPasos("JorgeLuis",10000);
usuario1.RegistrarPasos(6000);
usuario1.RegistrarPasos(4000);

usuario1.MostrarPasos();

Console.WriteLine(usuario1.MetaCumplida());

CalculadoraPasos usuario2 = new CalculadoraPasos("AnaMaria", 14000);
usuario2.RegistrarPasos(5000);
usuario2.RegistrarPasos(5000);

usuario2.MostrarPasos();

Console.WriteLine(usuario2.MetaCumplida());

