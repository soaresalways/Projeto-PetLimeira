using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;

namespace PetLimeira.Services
{
    //Serviço resposável por gerar e verificar o hash da senha do usuário.
    //Usa SHA-256 para gerar o hash da senha (que já vem por padrão com o .NET).
    //Transforma a senha em uma sequência de 256 bits, normalmente representada como uma sequência de 64 caracteres hexadecimais.
    public class HashSenha
    {
        //Método que recebe a senha informada e devolve o hash em texto.
        public static string GerarSenhaHash(string senha)
        {
            //Transforma a senha em uma sequência de bytes e calcula o hash.
            byte[] bytes = Encoding.UTF8.GetBytes(senha);
            byte[] hash = SHA256.HashData(bytes);

            //Converter o hash para uma string hexadecimal e retornar.
            return Convert.ToHexString(hash);
        }


        //Método para conferir se a senha digitada corresponde ao hash armazenado no banco de dados.
        //Recebe a senha digitada pelo usuário, o hash armazenado no banco de dados e compara os dois.
        // Se forem iguais, retorna true = verdadeiro, caso contrário, retorna false = falso.
        public static bool Verificar(string senha, string hashArmazenado) //"bool" ou "boolean" é um tipo de dado que pode ter apenas dois valores: verdadeiro (true) ou falso (false).
        {
            //Gera a senha, compara e retorna verdadeiro ou falso.
            return GerarSenhaHash(senha) == hashArmazenado;
        }
    }
}
