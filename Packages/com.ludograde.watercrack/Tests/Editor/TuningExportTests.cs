using System.Collections.Generic;
using NUnit.Framework;

namespace LudoGrade.WaterCrack.Editor.Tests
{
    public sealed class TuningExportTests
    {
        [Test]
        public void Document_ListsEveryAssetWithItsData()
        {
            List<ExportedAsset> assets = new()
            {
                new ExportedAsset { Name = "Goblin", Path = "Assets/Data/Goblin.asset", Guid = "abc", Json = "{\n    \"gold\": 5\n}" },
                new ExportedAsset { Name = "Troll", Path = "Assets/Data/Troll.asset", Guid = "def", Json = "{ \"gold\": 40 }" },
            };

            string document = TuningExport.BuildDocument("Game.EnemyData", assets, "6000.3.9f1");

            StringAssert.Contains("\"tool\": \"WaterCrack\"", document);
            StringAssert.Contains("\"type\": \"Game.EnemyData\"", document);
            StringAssert.Contains("\"unityVersion\": \"6000.3.9f1\"", document);
            StringAssert.Contains("\"count\": 2", document);
            StringAssert.Contains("\"name\": \"Goblin\"", document);
            StringAssert.Contains("\"guid\": \"def\"", document);
            StringAssert.Contains("\"gold\": 5", document);
            StringAssert.Contains("\"data\": { \"gold\": 40 }", document);
        }

        [Test]
        public void Document_WithNoAssets_HasAnEmptyList()
        {
            string document = TuningExport.BuildDocument("Game.EnemyData", new List<ExportedAsset>());

            StringAssert.Contains("\"count\": 0", document);
            StringAssert.Contains("\"assets\": []", document);
        }

        [Test]
        public void Document_EmptyData_BecomesAnEmptyObject()
        {
            List<ExportedAsset> assets = new() { new ExportedAsset { Name = "Blank", Json = "  " } };

            StringAssert.Contains("\"data\": {}", TuningExport.BuildDocument("T", assets));
        }

        [Test]
        public void Document_IsBalanced()
        {
            List<ExportedAsset> assets = new()
            {
                new ExportedAsset { Name = "A \"quoted\" name", Json = "{ \"list\": [1, 2, 3], \"inner\": { \"x\": 1 } }" },
                new ExportedAsset { Name = "B", Json = "{}" },
            };

            string document = TuningExport.BuildDocument("T", assets);

            Assert.AreEqual(Count(document, '{'), Count(document, '}'));
            Assert.AreEqual(Count(document, '['), Count(document, ']'));
        }

        [TestCase("plain", "\"plain\"")]
        [TestCase("say \"hi\"", "\"say \\\"hi\\\"\"")]
        [TestCase("C:\\Path", "\"C:\\\\Path\"")]
        [TestCase("line\nbreak", "\"line\\nbreak\"")]
        [TestCase("", "\"\"")]
        public void Quote_EscapesJsonCharacters(string value, string expected)
        {
            Assert.AreEqual(expected, TuningExport.Quote(value));
        }

        [Test]
        public void Quote_EscapesControlCharacters()
        {
            Assert.AreEqual("\"\\u0001\"", TuningExport.Quote("\u0001"));
        }

        [TestCase("Game.EnemyData", "Game.EnemyData.json")]
        [TestCase("Game.Generic`1[Item]", "Game.Generic_1_Item_.json")]
        [TestCase("", "Unnamed.json")]
        public void FileName_IsSafe(string typeName, string expected)
        {
            Assert.AreEqual(expected, TuningExport.FileNameFor(typeName));
        }

        [Test]
        public void TypeList_SplitsTrimsAndDropsDuplicates()
        {
            List<string> names = TuningExport.ParseTypeList(" EnemyData, WeaponData;EnemyData ,, ");

            CollectionAssert.AreEqual(new[] { "EnemyData", "WeaponData" }, names);
        }

        [Test]
        public void TypeList_EmptyInput_IsEmpty()
        {
            Assert.IsEmpty(TuningExport.ParseTypeList(null));
            Assert.IsEmpty(TuningExport.ParseTypeList("   "));
        }

        [TestCase("EnemyData", true)]
        [TestCase("Game.EnemyData", true)]
        [TestCase("enemydata", false)]
        [TestCase("Other.EnemyData", false)]
        public void TypeNames_MatchByFullOrShortName(string requested, bool expected)
        {
            Assert.AreEqual(expected, TuningExport.MatchesTypeName("Game.EnemyData", "EnemyData", requested));
        }

        private static int Count(string text, char c)
        {
            int count = 0;
            foreach (char each in text)
                if (each == c)
                    count++;

            return count;
        }
    }
}
