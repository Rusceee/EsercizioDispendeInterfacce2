using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace EsercizioDispendeInterfacce2
{
    public class Veicolo : IStampaDati
    {
        protected Guid id;
        protected tipoVeicolo tipo;
        protected string modello;
        protected string targa;
        protected int posti;
        protected string nome;
        
        
        public Veicolo(tipoVeicolo tipo,string modello, string targa, int posti, string nome)
        {
            id = Guid.NewGuid();
            this.tipo = tipo;
            this.modello = modello;
            this.targa = targa;
            this.posti = posti;
            this.nome = nome;
        }

        public void StampaDati()
        {
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Modello: {modello}");
            Console.WriteLine($"Targa: {targa}");
            Console.WriteLine($"Posti: {posti}");
            Console.WriteLine($"Nome: {nome}");
        }

        public static bool operator ==(Veicolo v1, Veicolo v2)
        {
            if(v1.tipo != v2.tipo)
            {
                throw new InvalidOperationException("I veicoli non sono dello stesso tipo");
            }
            return v1.posti == v2.posti;
        }
        public static bool operator !=(Veicolo v1, Veicolo v2)
        {
            if (v1.tipo != v2.tipo)
            {
                throw new InvalidOperationException("I veicoli non sono dello stesso tipo");
            }
            return !(v1.posti == v2.posti);
        }
    }
}
