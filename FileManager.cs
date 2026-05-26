using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace WarehouseSystem
{
    class FileManager
    {
        public static void Save<T>(string fileName, List<T> data)
        {
            BinaryFormatter formatter = new BinaryFormatter();

            FileStream fs = new FileStream(fileName, FileMode.Create);

            formatter.Serialize(fs, data);

            fs.Close();
        }

        public static List<T> Load<T>(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return new List<T>();
            }

            BinaryFormatter formatter = new BinaryFormatter();

            FileStream fs = new FileStream(fileName, FileMode.Open);

            List<T> data = (List<T>)formatter.Deserialize(fs);

            fs.Close();

            return data;
        }
    }
}
