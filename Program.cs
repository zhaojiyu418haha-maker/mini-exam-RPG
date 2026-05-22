using System;
using System.Threading.Tasks;

namespace RPG
{
    class PlayerProfile
    {
        public string PlayerName { get; }          // 只读，不能改名
        public int BloodFlow { get; set; }          // 可修改


        public PlayerProfile(string playerName, int bloodflow, int score)
        {
            PlayerName = playerName;

            BloodFlow = bloodflow;
        }
    }

    class GameReserve
    {

    }

    public class ExtractText
    {


        //public void touchfile()
        //{
        //    string filePath = @"""Z:\C#\RPG考试\RPG game\RPG game\quests.txt""";

        //    if (File.Exists(filePath))
        //    {
        //        using (StreamReader reader = new StreamReader(filePath))
        //        {
        //            string line;

        //            while ((line = reader.ReadLine()) != null)
        //            {
        //                Console.WriteLine(line);
        //            }

        //        }
        //    }
        //}

    }

    class R1
    {
        static void Main(string[] args)
        {
            string filePath = @"Z:\C#\RPG考试\RPG game\RPG game\quests.txt";

            Console.WriteLine("Загрузка квестов из файла quests.txt...");
            
            if (File.Exists(filePath))
            {

                //string content = File.ReadAllText(filePath);

                //Console.WriteLine("Загрузка"+content);

                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        Console.WriteLine("Загрузка: " + line);
                    }

                }
            }
            else
            {
                Console.WriteLine("文件不存在");
            }
        }


    }




}

