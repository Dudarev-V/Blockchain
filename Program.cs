using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

//Для работы требуется пакет Blake3 и .NET v8

namespace Blockchain
{
    class Aux
    {
        static String Blake(String data)
        {
            return "";
        }
    }

    class User
    {
        String name;
        uint count;

        User(String name, uint count)
        {
            this.name = name;
            this.count = count;
        }

        public bool Withdraw(uint amount) 
        { 
            if (count - amount < 0) return false; 
            else
            {
                count -= amount;
                return true;
            }
                
        }

        public bool Deposit(uint amount)
        {
            count += amount;
            return true;
        }

    }

    struct Data
    {
        String sender;
        String receiver;
        uint amount;
        String desc;

        public Data(String sender, String receiver, uint amount, String desc)
        {
            this.sender = sender;
            this.receiver = receiver;
            this.amount = amount;
            this.desc = desc;
        }

        String toString() { return sender + receiver + amount.ToString() + desc; }
    }

    class Block
    {
        int index;
        UInt64 time;
        Data data;
        String hash;
        String previous_hash;
        int mine_aux;

        public Block(int index, Data data, String previous_hash, UInt64 time)
        {
            this.index = index;
            this.data = data;
            this.previous_hash = previous_hash;
            this.time = time;

            hash = Calc_hash();
            mine_aux = int.MinValue;
        }

        public String Calc_hash()
        {
            String alldata = index.ToString() + time.ToString() + data.ToString() + hash + previous_hash + mine_aux.ToString();
            return Blake(alldata);
        }

        public void Mine(byte zeros)
        {
            String target = ""; for (int i = 0; i < zeros; i++) target += "*";
            do
            {
                hash = Calc_hash();
                mine_aux++;

            } while (hash.Substring(0, zeros) != target);
        }

        public String Get_hash() { return hash; }
        public String Get_previous_hash() { return previous_hash; }
    }

    class Blockchain
    {
        List<Block> chain;
        byte zeros;
        UInt64 time;

        Blockchain(byte zeros)
        {
            this.zeros = zeros;
            time = 0;

            chain.Add(new Block(chain.Count, new Data(null, null, null, "Genesis"), "0", time));
            chain[0].Mine(zeros);
            time++;
        }

        public void AddBlock(Data data)
        {
            Block input = new Block(chain.Count, data, chain[chain.Count - 1].Get_hash(), time);
            input.Mine(zeros);
            chain.Add(input);
            time++;
        }

        public bool Check()
        {
            if (chain.Count > 1)
                for (int i = 1; i < chain.Count; i++)
                {
                    if (chain[i].Get_hash() != chain[i].Calc_hash()) return false;
                    if (chain[i].Get_previous_hash() != chain[i - 1].Get_hash()) return false;
                }
           
            return true;
        }
    }

    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}







