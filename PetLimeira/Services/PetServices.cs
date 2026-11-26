using PetLimeira.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetLimeira.Services
{
    public class PetServices
    {

        private void ListarAnimaisCadastrados()
        {
            var banco = new BancoContext();

            var animais = banco.ControlePet.ToList();
        }

    }
}
