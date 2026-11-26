using System;
using System.Collections.Generic;
using System.Text;

namespace PetLimeira.Services
{
    internal class Mensagem
    {
        //Método para aviso
        public static void Aviso(string msg)
        {
            MessageBox.Show(
            msg,
            "Aviso",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
            );
        }
        //Método para aviso
        public static void Erro(string msg)
        {
            MessageBox.Show(
            msg,
            "Erro",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );


        }
    }
}
