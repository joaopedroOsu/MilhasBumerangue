Double persentualBonus, persentualRetorno;
int persentualTransferir, pontosReduzir,pontosacrescentar;

Console.WriteLine("--- Milhas Bumerangue ---");
Console.WriteLine();

Console.Write("Percentual de bônus.....: ");
persentualBonus = Convert.ToDouble(Console.ReadLine());

Console.Write("Percentual de retorno...: ");
persentualRetorno = Convert.ToDouble(Console.ReadLine());

Console.Write("Pontos a transferir.....: ");
persentualTransferir = Convert.ToInt32(Console.ReadLine());

pontosReduzir = Convert.ToInt32(persentualTransferir - (persentualRetorno / 100) * persentualTransferir);
pontosacrescentar = Convert.ToInt32(persentualTransferir + (persentualBonus / 100) * persentualTransferir);

Console.WriteLine();
Console.WriteLine($"Pontos a reduzir na origem........:  {pontosReduzir}");
Console.WriteLine($"Pontos a acrescentar no destino...:  {pontosacrescentar}");
