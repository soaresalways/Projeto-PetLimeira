using PetLimeira.Data;
using PetLimeira.Models;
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

        public static void AdicionarAnimal(Pet animal)
        {
            var banco = new BancoContext();
            banco.ControlePet.Add(animal);
            banco.SaveChanges();
        }

        public static void DeletarAnimal(int id)
        {
            var banco = new BancoContext();
            var animal = banco.ControlePet.Find(id);
            if (animal != null)
            {
                banco.ControlePet.Remove(animal);
                banco.SaveChanges();
            }
        }

        public static void AtualizarAnimal(Pet animal)
        {
            var banco = new BancoContext();
            banco.ControlePet.Update(animal);
            banco.SaveChanges();
        }


    }
}
