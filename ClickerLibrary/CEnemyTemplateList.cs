using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ClickerLibrary
{
    public class CEnemyTemplateList
    {
        //Список противников из класса CEnemyTemplate List<CEnemyTemplate> enemies;
        List<CEnemyTemplate> enemies;
        public CEnemyTemplateList()
        {
            enemies = new List<CEnemyTemplate>();
        }
        public void AddEnemy(string name, string iconName, int baseLife, double lifeModifier, int baseGold, double goldModifier, double spawnChance)
        {
            CEnemyTemplate newEnemy = new CEnemyTemplate(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance);
            enemies.Add(newEnemy);
        }

        public CEnemyTemplate GetEnemyByName(string name) => enemies.First(x => x.name == name);
        public void DeleteEnemyByName(string name) => enemies.Remove(enemies.First(x => x.name == name));
        public List<string> GetListOfEnemyNames() => enemies.Select(x => x.name).ToList();
        public void ClearList() => enemies.Clear();
        public void SaveToJson()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            string path = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads\\enemy_list.json";
            var json = JsonSerializer.Serialize(enemies, options);//преобразование списка в джсон
            File.WriteAllText(path, json);
        }
        public void LoadToJson(string path)
        {
            var json = File.ReadAllText(path);
            var items = JsonSerializer.Deserialize<List<CEnemyTemplate>>(json); 
            if (items != null)
            {
                ClearList();
                enemies.AddRange(items);
            }
        }
    }
}
