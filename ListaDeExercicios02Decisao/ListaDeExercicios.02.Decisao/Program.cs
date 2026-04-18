//Exercício 1: entrar, via teclado, com dois valores e exibir o maior deles.
Console.WriteLine("Exercício 1: entrar, via teclado, com dois valores e exibir o maior deles.");
Console.Write("Digite o primeiro valor: ");
double varPrimeiraEX1 = double.Parse(Console.ReadLine()); //primeiro valor
Console.Write("Digite o segundo valor: ");
double varSegundaEX1 = double.Parse(Console.ReadLine()); //segundo valor
if (varPrimeiraEX1 > varSegundaEX1) 
{
    Console.WriteLine("O maior valor é: {0}", varPrimeiraEX1); //exibe a primeira variável caso ela seja maior que a segunda
}
else 
{
    Console.WriteLine("O maior valor é: {0}", varSegundaEX1); //exibe a segunda variável caso ela seja maior que a primeira
}
Console.ReadLine();
Console.Clear();

//Exercício 2: entrar via teclado com dois valores e exibir o maior deles. Înformar que são iguais, caso sejam.
Console.WriteLine("Exercício 2: entrar via teclado com dois valores e exibir o maior deles. Înformar que são iguais, caso sejam.");
Console.Write("Digite o primeiro valor: ");
double varPrimeiraEX2 = double.Parse(Console.ReadLine()); //primeiro valor
Console.Write("Digite o segundo valor: ");
double varSegundaEX2 = double.Parse(Console.ReadLine()); //segundo valor
if (varPrimeiraEX2 > varSegundaEX2)
{
    Console.WriteLine("O maior valor é: {0}", varPrimeiraEX2); //exibe a primeira variável caso ela seja maior que a segunda
} 
else if (varPrimeiraEX2 == varSegundaEX2)
{
    Console.WriteLine("Os valores {0} e {1} são iguais", varPrimeiraEX2, varSegundaEX2); //exibe que os valores são iguais caso a primeira variável seja igual a segunda
} 
else 
{
    Console.WriteLine("O maior valor é: {0}", varSegundaEX2); //exibe a segunda variável caso ela seja maior que a primeira
}
Console.ReadLine();
Console.Clear();

//Exercício 3: entrar via teclado com três valores e exibir o maior deles.
Console.WriteLine("Exercício 3: entrar via teclado com três valores e exibir o maior deles.");
Console.Write("Digite o primeiro valor: ");
double varPrimeiraEX3 = double.Parse(Console.ReadLine()); //primeiro valor
Console.Write("Digite o segundo valor: ");
double varSegundaEX3 = double.Parse(Console.ReadLine()); //segundo valor
Console.Write("Digite o terceiro valor: ");
double varTerceiraEX3 = double.Parse(Console.ReadLine()); //terceiro valor
if (varPrimeiraEX3 > varSegundaEX3 && varPrimeiraEX3 > varTerceiraEX3)
{
    Console.WriteLine("O maior valor entre {0}, {1} e {2} é: {3}", varPrimeiraEX3, varSegundaEX3, varTerceiraEX3, varPrimeiraEX3); //exibe o primeiro valor caso ele seja maior que o segundo e o terceiro
} 
else if (varSegundaEX3 > varPrimeiraEX3 && varSegundaEX3 > varTerceiraEX3) 
{
    Console.WriteLine("O maior valor entre {0}, {1}, e {2} é: {3}", varPrimeiraEX3, varSegundaEX3, varTerceiraEX3, varSegundaEX3); //exibe o segundo valor caso ele seja maior que o primeiro e o terceiro
} 
else if (varTerceiraEX3 > varPrimeiraEX3 && varTerceiraEX3 > varSegundaEX3)
{
    Console.WriteLine("O maior valor entre {0}, {1}, e {2} é: {3}", varPrimeiraEX3, varSegundaEX3, varTerceiraEX3, varTerceiraEX3); //exibe o terceiro valor caso ele seja maior que o primeiro e o segundo
}
else
{
    Console.WriteLine("Não há o maior valor entre os três."); //exibe que não há maior valor entre os três caso o maior valor seja igual a, no mínimo, um dos outros valores
}
Console.ReadLine();
Console.Clear();

//Exercício 4: entrar, via teclado, com o valor da base e da altura de um retângulo. Em seguida, calcular, exibir a área e, caso ela seja maior que 100, exibir a mensagem "Terreno grande".
Console.WriteLine("Exercício 4: entrar, via teclado, com o valor da base e da altura de um retângulo. Em seguida, calcular, exibir a área e, caso ela seja maior que 100, exibir a mensagem Terreno grande");
Console.Write("Digite o valor da base do retângulo: ");
float varBaseRetanguloEX4 = float.Parse(Console.ReadLine()); //base do retângulo
Console.Write("Digite o valor da altura do retângulo: ");
float varAlturaRetanguloEX4 = float.Parse(Console.ReadLine()); //altura do retângulo
if ((varBaseRetanguloEX4 * varAlturaRetanguloEX4) <= 100)
{
    Console.WriteLine("A área do retângulo é: {0}", varBaseRetanguloEX4 * varAlturaRetanguloEX4); //exibe a área do retângulo
}
else
{
    Console.WriteLine("A área do retângulo é: {0}; Terreno grande", varBaseRetanguloEX4 * varAlturaRetanguloEX4); //exibe a área do retângulo e a mensagem "Terreno grande" caso a área seja maior que 100
}
Console.ReadLine();
Console.Clear();

//Exercício 5: entrar, via teclado, com o valor da base e da altura de um retângulo. Em seguida, calcular, exibir a área e, caso ela seja maior que 100, exibir a mensagem "Terreno grande" e, caso ela
//seja menor que 100, exibir a mensagem "Terreno Pequeno".
Console.WriteLine("entrar, via teclado, com o valor da base e da altura de um retângulo. Em seguida, calcular, exibir a área e, caso ela seja maior que 100, exibir a mensagem 'Terreno grande'. " +
    "Caso contrário, exibir a mensagem 'Terreno pequeno'");
Console.Write("Digite o valor da base do retângulo: ");
float varBaseRetanguloEX5 = float.Parse(Console.ReadLine()); //base do retângulo
Console.Write("Digite o valor da altura do retângulo: ");
float varAlturaRetanguloEX5 = float.Parse(Console.ReadLine()); //altura do retângulo
if ((varBaseRetanguloEX5 * varAlturaRetanguloEX5) <= 100)
{
    Console.WriteLine("A área do retângulo é: {0}; Terreno pequeno", varBaseRetanguloEX5 * varAlturaRetanguloEX5); //exibe a área do retângulo e a mensagem "Terreno pequeno" caso a área seja menor ou igual a 100
}
else
{
    Console.WriteLine("A área do retângulo é: {0}; Terreno grande", varBaseRetanguloEX5 * varAlturaRetanguloEX5); //exibe a área do retângulo e a mensagem "Terreno grande" caso a área seja maior que 100
}
Console.ReadLine();
Console.Clear();

//Exercício 6: informar o peso e a altura de uma pessoa e exibir se está abaixo do peso, se está com o peso ideal ou se está acima do peso.
Console.WriteLine("Exercício 6: informar o peso e a altura de uma pessoa e exibir se está abaixo do peso, se está com o peso ideal ou se está acima do peso.");
Console.Write("Digite o seu peso em KG: ");
float varPesoEX6 = float.Parse(Console.ReadLine()); // o peso do indivíduo
Console.Write("Digite a sua altura em metros: ");
float varAlturaEX6 = float.Parse(Console.ReadLine()); // a altura do indivíduo
float varRelacaoPesoAlturaEX6 = varPesoEX6 / (varAlturaEX6 * varAlturaEX6); //relação entre o peso e a altura do indivíduo
if (varRelacaoPesoAlturaEX6 < 20)
{
    Console.WriteLine("Abaixo do Peso. O valor da relação: {0}", varRelacaoPesoAlturaEX6); //exibe a mensagem "Abaixo do peso" caso a relação entre o peso e a altura seja menor que 20
}
else if (varRelacaoPesoAlturaEX6 >= 20 && varRelacaoPesoAlturaEX6 < 25)
{
    Console.WriteLine("Peso ideal. O valor da relação: {0}", varRelacaoPesoAlturaEX6); // exibe a mensagem "Peso ideal" caso a relação entre o peso e a altura seja maior ou igual a 20 e menor que 25
}
else
{
    Console.WriteLine("Acima do peso. O valor da relação: {0}", varRelacaoPesoAlturaEX6); //exibe a mensagem "Acima do peso" caso a relação entre o peso e a altura seja maior ou igual a 25
}
Console.ReadLine();
Console.Clear();

//Exercício 7: entrar, via teclado, com três valores, dizer se eles formam um triângulo e, caso formem, informar se formam um triângulo equilátero, isósceles ou escaleno.
Console.WriteLine("Exercício 7: entrar, via teclado, com três valores, dizer se eles formam um triângulo e, caso formem, informar se formam um triângulo equilátero, isósceles ou escaleno.");
Console.Write("Digite o primeiro valor: ");
int varPrimeiraEX7 = int.Parse(Console.ReadLine()); //primeiro valor
Console.Write("Digite o segundo valor: ");
int varSegundaEX7 = int.Parse(Console.ReadLine()); //segundo valor
Console.Write("Digite o terceiro valor: ");
int varTerceiraEX7 = int.Parse(Console.ReadLine()); //terceiro valor
if ((varPrimeiraEX7 + varSegundaEX7) > varTerceiraEX7 || (varPrimeiraEX7 + varTerceiraEX7) > varSegundaEX7 || (varSegundaEX7 + varTerceiraEX7) > varPrimeiraEX7) // verificação se os valores formam algum triângulo
{
    Console.WriteLine("Os valores informados formam um triângulo"); 
    if (varPrimeiraEX7 == varSegundaEX7 && varPrimeiraEX7 == varTerceiraEX7) // caso equilátero
    {
        Console.WriteLine("O triângulo em questão é equilátero");
    }
    else if (varPrimeiraEX7 == varSegundaEX7 || varPrimeiraEX7 == varTerceiraEX7 || varSegundaEX7 == varTerceiraEX7) // caso isósceles
    {
        Console.WriteLine("O triângulo em questão é isósceles");
    }
    else
    {
        Console.WriteLine("O triângulo em questão é escaleno"); // se não for nem equilátero, nem isósceles, então é escaleno
    }
}
else
{
    Console.WriteLine("Os valores informados não formam um triângulo");
}
Console.ReadLine();
Console.Clear();

//Exercício 8: entrar, via teclado, com três valores e verificar se formam um triângulo. Caso sim, dizer se é do tipo retângulo.
Console.WriteLine("Exercício 8: Entrar, via teclado, com três valores e verificar se formam um triângulo. Caso sim, dizer se pe do tipo retângulo.");
Console.Write("Digite o primeiro valor: ");
int varPrimeiraEX8 = int.Parse(Console.ReadLine()); //primeiro valor
Console.Write("Digite o segundo valor: ");
int varSegundaEX8 = int.Parse(Console.ReadLine()); //segundo valor
Console.Write("Digite o terceiro valor: ");
int varTerceiraEX8 = int.Parse(Console.ReadLine()); //terceiro valor
int varPrimeiraQuadradoEX8 = varPrimeiraEX8 * varPrimeiraEX8; //primeiro valor elevado ao quadrado
int varSegundaQuadradoEX8 = varSegundaEX8 * varSegundaEX8; //segundo valor elevado ao quadrado
int varTerceiraQuaradoEX8 = varTerceiraEX8 * varTerceiraEX8; //terceiro valor elevado ao quadrado
if ((varPrimeiraEX8 + varSegundaEX8) > varTerceiraEX8 || (varPrimeiraEX8 + varTerceiraEX8) > varSegundaEX8 || (varSegundaEX8 + varTerceiraEX8) > varPrimeiraEX8) // verificação se os valores formam algum triângulo
{
    Console.WriteLine("Os valores informados formam um triângulo");
    if ((varPrimeiraQuadradoEX8 + varSegundaQuadradoEX8) == varTerceiraQuaradoEX8 || (varPrimeiraQuadradoEX8 + varTerceiraQuaradoEX8) == varSegundaQuadradoEX8 || (varSegundaQuadradoEX8 + varTerceiraQuaradoEX8) == varPrimeiraQuadradoEX8)
    {
        Console.WriteLine("O triângulo em questão é do tipo retângulo"); //verificação se o triângulo é do tipo retângulo
    }
    else
    {
        Console.WriteLine("O triângulo em questão não é do tipo retângulo"); // caso o triângulo não seja do tipo retângulo
    }
}
else
{
    Console.WriteLine("Os valores informados não formam um triângulo");
}
Console.ReadLine();
//Exercício 9: entrar, via teclado, com o sexo, o peso e a altura de uma pessoa e retornar se ela está abaixo ou acima do peso à depender de seu sexo.
char varSexoEX9; //sexo do indivíduo
do
{
    Console.Clear();
    Console.WriteLine("Exercício 9: entrar, via teclado, com o sexo, o peso e a altura de uma pessoa e retornar se ela está abaixo ou acima do peso à depender de seu sexo.");
    Console.Write("Informe seu sexo, sendo M para masculino e F para feminino: ");
    varSexoEX9 = char.Parse(Console.ReadLine()); //sexo do indivíduo

} while (varSexoEX9 != 'M' && varSexoEX9 != 'F'); // repetição da estrutura até que o valor informado seja válido
Console.WriteLine("O valor informado é válido.");
if (varSexoEX9 == 'M')
{
    Console.WriteLine("Sexo masculino");
    Console.Write("Digite seu peso: ");
    float varPesoMasculinoEX9 = float.Parse(Console.ReadLine()); //peso do indivíduo do sexo masculino
    Console.Write("Digite sua altura: ");
    float varAlturaMasculinoEX9 = float.Parse(Console.ReadLine()); //altura do indivíduo do sexo masculino
    float varRelacaoPesoAlturaMasculinoEX9 = varPesoMasculinoEX9 / (varAlturaMasculinoEX9 * varAlturaMasculinoEX9); //relação entre peso e altura do indivíduo do sexo masculino
    if (varRelacaoPesoAlturaMasculinoEX9 < 20) 
    {
        Console.WriteLine("Abaixo do Peso. O valor da relação é: {0}", varRelacaoPesoAlturaMasculinoEX9);
    } 
    else if (varRelacaoPesoAlturaMasculinoEX9 >= 20 && varRelacaoPesoAlturaMasculinoEX9 < 25)
    {
        Console.WriteLine("Peso ideal. O valor da relação é: {0}", varRelacaoPesoAlturaMasculinoEX9);
    }
    else
    {
        Console.WriteLine("Acima do peso. O valor da relação é: {0}", varRelacaoPesoAlturaMasculinoEX9);
    }
}
else
{
    Console.WriteLine("Sexo feminino");
    Console.Write("Digite seu peso: ");
    float varPesoFemininoEX9 = float.Parse(Console.ReadLine()); //peso do indivíduo do sexo feminino
    Console.Write("Digite sua altura: ");
    float varAlturaFemininoEX9 = float.Parse(Console.ReadLine()); //altura do indivíduo do sexo feminino
    float varRelacaoPesoAlturaFemininoEX9 = varPesoFemininoEX9 / (varAlturaFemininoEX9 * varAlturaFemininoEX9); //relação entre peso e altura do indivíduo do sexo feminino
    if (varRelacaoPesoAlturaFemininoEX9 < 19)
    {
        Console.WriteLine("Abaixo do peso. O valor da relação é: {0}", varRelacaoPesoAlturaFemininoEX9);
    }
    else if (varRelacaoPesoAlturaFemininoEX9 >= 19 && varRelacaoPesoAlturaFemininoEX9 < 24) 
    {
        Console.WriteLine("Peso ideal. O valor da relação é: {0}", varRelacaoPesoAlturaFemininoEX9);
    }
    else
    {
        Console.WriteLine("Acima do peso. O valor da relação é: {0}", varRelacaoPesoAlturaFemininoEX9);
    }
}
Console.ReadLine();
Console.Clear();

//Exercício 10: entrar, via teclado, com o valor de duas notas de um aluno, calcular a média e informar se o mesmo foi, ou não, aprovado, sendo que a média de aprovação é 5.
Console.WriteLine("Exercício 10: entrar, via teclado, com o valor de duas notas de um aluno, calcular a média e informar se o mesmo foi, ou não, aprovado.");
Console.Write("Digite a primeira nota: ");
float varPrimeiraNotaEX10 = float.Parse(Console.ReadLine()); // primeira nota
Console.Write("Digite a segunda nota: ");
float varSegundaNotaEX10 = float.Parse(Console.ReadLine()); // segunda nota
float varMediaEX10 = (varPrimeiraNotaEX10 + (2 * varSegundaNotaEX10)) / 3; //calculo da média das notas
if (varMediaEX10 < 5)
{
    Console.WriteLine("Reprovado");
}
else
{
    Console.WriteLine("Aprovado");
}
Console.ReadLine();
Console.Clear();

//Exercício 11: entrar, via teclado, com o valor de duas notas de um aluno e calcular o quanto ele deve pontuar, na segunda prova, para que ele seja aprovado, sendo que a média para aprovação é 5.
Console.WriteLine("Exercício 11: entrar, via teclado, com o valor de duas notas de um aluno e calcular o quanto ele deve pontuar, na segunda prova, para que ele seja aprovado, sendo que a média para aprovação é 5.");
Console.Write("Digite a primeira nota: "); 
double varPrimeiraNotaEX11 = double.Parse(Console.ReadLine()); // primeira nota 

//considerando (x + 2y) / 3 = 5, em que x é a primeira nota e y é a segunda nota, tem-se que, através da manipulação da expressão, y = (15 - x) / 2
double varSegundaNotaEX11 = (15 - varPrimeiraNotaEX11) / 2;
Console.WriteLine($"O aluno deve pontuar {varSegundaNotaEX11} para aprovação");
Console.ReadLine();
Console.Clear();