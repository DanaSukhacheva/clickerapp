using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ClickerLibrary
{
    public class CEnemyTemplate
    {
        public string name { get; }//название противника
        public string iconName { get; }//название иконки

        //атрибуты здоровья
        public int baseLife { get; }
        public double lifeModifier { get; }

        //атрибуты золота за победу
        public int baseGold { get; }
        public double goldModifier { get; }
        public double spawnChance { get; }//шанс на появление

        [JsonConstructor]
        public CEnemyTemplate(string name, string iconName, int baseLife, double lifeModifier, int baseGold, double goldModifier, double spawnChance)
        {
            this.name = name;
            this.iconName = iconName;
            this.baseLife = baseLife;
            this.lifeModifier = lifeModifier;
            this.baseGold = baseGold;
            this.goldModifier = goldModifier;
            this.spawnChance = spawnChance;
        }

        public string Name() => name;
        public string IconName() => iconName;
        public int BaseLife() => baseLife;
        public double LifeModifier() => lifeModifier;
        public int BaseGold() => baseGold;
        public double GoldModifier() => goldModifier;
        public double SpawnChance() => spawnChance;
    }
}
