using System;
using System.Collections.Generic;
using System.IO;
using KnowledgeSpace;
using MainScripts.UI.Customization;
using UnityEngine;

namespace MainScripts.Manager
{
    public class SaveGameManager : Singleton<SaveGameManager>
    {
        [Header("save manager")]
        public string kSAlgFileName = "knowledgespaceAlg.json";
        public string KsAlgFilePath => Application.streamingAssetsPath + "\\" + kSAlgFileName;
        public string kSGeoFileName = "knowledgespaceGeo.json";
        public string KsGeoFilePath => Application.streamingAssetsPath + "\\" + kSGeoFileName;
        public string ksRelFileName = "knowledgespaceRel.json";
        public string KsRelFilePath => Application.streamingAssetsPath + "\\" + ksRelFileName;
        public string savedDataFileName = "savedData.json";
    
        public string SavedDataFilePath => Application.streamingAssetsPath + "\\" + savedDataFileName;
        [Header("Common Saved Data")]
        public SavedData savedData1;
        [Header("Algebra KnowledgeSpace")]
        public KnowledgeSpaceAlg loadedAlgKs;
        public bool algInitialPlay;
        [Header("Geometry KnowledgeSpace")]
        public KnowledgeSpaceGeo loadedGeoKs;
        public bool geoInitialPlay;
        [Header("Relation KnowledgeSpace")]
        public KnowledgeSpaceRel loadedRelKs;
        public bool relInitialPlay;

        public CustomizationButtonControl customizationButtonControl;


        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(this);
        }
        
        public void LoadOrCreateDataFromFiles()
        {
            if(File.Exists(SavedDataFilePath))
            {
                savedData1 = SavedData.CreateFromJSON(File.ReadAllText(SavedDataFilePath));
                Debug.Log("load day&gold success");
            }
            else
            {
                savedData1 = new SavedData();
                File.WriteAllText(SavedDataFilePath,JsonUtility.ToJson(savedData1, true));
                Debug.LogWarning("No day file detected, ceating a new one at: " + SavedDataFilePath);
            }

            InitializeAlgKSfromFile();
            InitializeGeoKSfromFile();
            InitializeRelKSfromFile();
        }
        public void DeleteSavedFiles()
        {
            if(File.Exists(KsAlgFilePath))
            {
                File.Delete(KsAlgFilePath);
            }
            if(File.Exists(KsGeoFilePath))
            {
                File.Delete(KsGeoFilePath);
            }
            if(File.Exists(KsRelFilePath)) 
            {
                File.Delete(KsRelFilePath);
            }
            if(File.Exists(SavedDataFilePath))
            {
                File.Delete(SavedDataFilePath);
            }
        }
        public void SaveCurrentData()
        {
            savedData1.numberOfDay=GameManager.Instance.numberOfDay;
            savedData1.gold=BagManager.Instance.bagData.Gold;
            savedData1.unlockedSkins = GetUnlockedSkins();
            savedData1.unlockedShopkeeperSkins = CustomizationManager.Instance.unlockedShopkeeperSkins;
            savedData1.unlockedWitchSkins = CustomizationManager.Instance.unlockedWitchSkins;
            savedData1.unlockedRuneSkins = CustomizationManager.Instance.unlockedRuneSkins;
            savedData1.currentSkin = CustomizationManager.Instance.currentSkinIndex;
            savedData1.currentShopkeeperSkin = CustomizationManager.Instance.currentShopkeeperSkin;
            savedData1.currentWitchSkin = CustomizationManager.Instance.currentWitchSkin;
            savedData1.currentRuneSkin = CustomizationManager.Instance.currentRuneSkin;
            loadedAlgKs = KnowledgeSpaceManager.Instance.algKSManager.currentAlgKS;
            loadedGeoKs = KnowledgeSpaceManager.Instance.geoKSManager.currentGeoKS;
            loadedRelKs = KnowledgeSpaceManager.Instance.relKSManager.currentRelKS;
            File.WriteAllText(SavedDataFilePath,JsonUtility.ToJson(savedData1, true));
            File.WriteAllText(KsAlgFilePath, JsonUtility.ToJson(loadedAlgKs, true));
            File.WriteAllText(KsGeoFilePath, JsonUtility.ToJson(loadedGeoKs, true));
            File.WriteAllText(KsRelFilePath, JsonUtility.ToJson(loadedRelKs, true));
            Debug.Log("Data saved successfully!");
        }

        private List<int> GetUnlockedSkins()
        {
            return CustomizationManager.Instance.unlockedSkin;
        }

        // for algebra KnowledgeSpace file
        private static readonly List<ItemAlg> AlgItems = new()
        {
            new ItemAlg("add", "Addition",KnowledgeSpaceAlgID.add , new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemAlg("sub", "Subtraktion",KnowledgeSpaceAlgID.sub , new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemAlg("muK", "Multiplikation", KnowledgeSpaceAlgID.muK ,new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemAlg("diK", "Division", KnowledgeSpaceAlgID.diK ,new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemAlg("diS", "Schr. Division",KnowledgeSpaceAlgID.diS , new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemAlg("mixK", "Mischrechnung",KnowledgeSpaceAlgID.mixK, new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemAlg("muS", "Schr. Multiplikation",KnowledgeSpaceAlgID.muS , new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemAlg("mixS", "Schr. Mischrechnung",KnowledgeSpaceAlgID.mixS , new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
        };
        public static readonly List<Tuple<ItemAlg, ItemAlg>> AlgDependencies = new() { new Tuple<ItemAlg, ItemAlg>(AlgItems[0], AlgItems[1]),
            new Tuple<ItemAlg, ItemAlg>(AlgItems[0], AlgItems[2]),
            new Tuple<ItemAlg, ItemAlg>(AlgItems[1], AlgItems[3]),
            new Tuple<ItemAlg, ItemAlg>(AlgItems[1], AlgItems[4]),
            new Tuple<ItemAlg, ItemAlg>(AlgItems[2], AlgItems[4]),
            new Tuple<ItemAlg, ItemAlg>(AlgItems[2], AlgItems[5]),
            new Tuple<ItemAlg, ItemAlg>(AlgItems[3], AlgItems[6]),
            new Tuple<ItemAlg, ItemAlg>(AlgItems[4], AlgItems[7]),
            new Tuple<ItemAlg, ItemAlg>(AlgItems[5], AlgItems[7])};

        private void InitializeAlgKSfromFile()
        {
            var needConstruct=false;
            //Initialize or Load KnowledgeSpace
            if (!File.Exists(KsAlgFilePath))
            {
                needConstruct=true;
                loadedAlgKs = new KnowledgeSpaceAlg(AlgItems, AlgDependencies);
                File.WriteAllText(KsAlgFilePath, JsonUtility.ToJson(loadedAlgKs, true));
                algInitialPlay = true;
                Debug.LogWarning("No KS file detected, ceating a new one at: " + KsAlgFilePath);
            }
            else 
            {
                loadedAlgKs = KnowledgeSpaceAlg.CreateFromJSON(File.ReadAllText(KsAlgFilePath));
                Debug.Log("load AlgKS success");
            }
            if(needConstruct)
            {
                foreach(var ksState in loadedAlgKs.LearningSpace)
                {
                    ksState.UpdateStateParameters();
                }
                File.WriteAllText(KsAlgFilePath, JsonUtility.ToJson(loadedAlgKs, true));
            }
        }

        // for geometry KnowledgeSpace file
        private static readonly List<ItemGeo> GeoItems = new()
        {
            new ItemGeo("TC", "TrianglePerimeter",KnowledgeSpaceGeoID.TriC , new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemGeo("TS", "TriangleArea",KnowledgeSpaceGeoID.TriS , new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemGeo("RC", "RectanglePerimeter", KnowledgeSpaceGeoID.RectC ,new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemGeo("RS", "RectangleArea", KnowledgeSpaceGeoID.RectS ,new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemGeo("PS", "ParallelogramArea",KnowledgeSpaceGeoID.ParalS , new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            /*new ItemGeo("OS", "CircleArea",KnowledgeSpaceGeoID.CirS, new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                                                                        new AssessmentParameter("base", 0.5),
                                                                        new AssessmentParameter("initial", 2.0)
        }),
        new ItemGeo("OC", "CircleCircumference",KnowledgeSpaceGeoID.CirC , new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                                                                                    new AssessmentParameter("base", 0.5),
                                                                                    new AssessmentParameter("initial", 2.0)
        }),*/
            new ItemGeo("TRS", "TrapezoidArea",KnowledgeSpaceGeoID.TrapS , new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
        };
        public static readonly List<Tuple<ItemGeo, ItemGeo>> GeoDependencies = new(){new Tuple<ItemGeo, ItemGeo>(GeoItems[0], GeoItems[1]),
            new Tuple<ItemGeo, ItemGeo>(GeoItems[0], GeoItems[2]),
            new Tuple<ItemGeo, ItemGeo>(GeoItems[1], GeoItems[3]),
            new Tuple<ItemGeo, ItemGeo>(GeoItems[1], GeoItems[4]),
            new Tuple<ItemGeo, ItemGeo>(GeoItems[2], GeoItems[4]),
            //new Tuple<ItemGeo, ItemGeo>(geoItems[2], geoItems[5]),
            //new Tuple<ItemGeo, ItemGeo>(geoItems[3], geoItems[6]),
            //new Tuple<ItemGeo, ItemGeo>(geoItems[4], geoItems[7]),
            //new Tuple<ItemGeo, ItemGeo>(geoItems[5], geoItems[7])};
            new Tuple<ItemGeo, ItemGeo>(GeoItems[4], GeoItems[5])};//remove this when commenting circles back in.

        private void InitializeGeoKSfromFile()
        {
            var needConstruct=false;
            //Initialize or Load KnowledgeSpace
            if (!File.Exists(KsGeoFilePath))
            {
                needConstruct=true;
                loadedGeoKs = new KnowledgeSpaceGeo(GeoItems, GeoDependencies);
                File.WriteAllText(KsGeoFilePath, JsonUtility.ToJson(loadedGeoKs, true));
                geoInitialPlay = true;
                Debug.LogWarning("No KS file detected, ceating a new one at: " + KsGeoFilePath);
            }
            else 
            {
                loadedGeoKs = KnowledgeSpaceGeo.CreateFromJSON(File.ReadAllText(KsGeoFilePath));
                Debug.Log("load GeoKS success");
            }
            if(needConstruct)
            {
                foreach(var ksState in loadedGeoKs.LearningSpace)
                {
                    ksState.UpdateStateParameters();
                }
                File.WriteAllText(KsGeoFilePath, JsonUtility.ToJson(loadedGeoKs, true));
            }
        
        }

        // for relation KnowledgeSpace file
        private static readonly List<ItemRel> RelItems = new()
        {
            new ItemRel("sgt", "Small Greater Than", KnowledgeSpaceRelID.sgt, new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemRel("gt", "Greater Than", KnowledgeSpaceRelID.gt, new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemRel("lt", "Lesser Than", KnowledgeSpaceRelID.lt, new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemRel("neq", "Not Equal", KnowledgeSpaceRelID.neq, new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemRel("xeq", "Lesser Or Greater Or Equal", KnowledgeSpaceRelID.xeq, new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemRel("bxt", "Big Lesser Or Greater Than", KnowledgeSpaceRelID.bxt, new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemRel("bneq", "Big Not Equal", KnowledgeSpaceRelID.bneq, new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
            new ItemRel("bxeq", "Big Lesser Or Greater Or Equal", KnowledgeSpaceRelID.bxeq, new List<AssessmentParameter>(){ new AssessmentParameter("time", 2.0),
                new AssessmentParameter("base", 0.5),
                new AssessmentParameter("initial", 2.0)
            }),
        };
        public static readonly List<Tuple<ItemRel, ItemRel>> RelDependencies = new()
        {
            new Tuple<ItemRel, ItemRel>(RelItems[0], RelItems[1]),
            new Tuple<ItemRel, ItemRel>(RelItems[0], RelItems[3]),
            new Tuple<ItemRel, ItemRel>(RelItems[1], RelItems[2]),
            new Tuple<ItemRel, ItemRel>(RelItems[2], RelItems[4]),
            new Tuple<ItemRel, ItemRel>(RelItems[3], RelItems[4]),
            new Tuple<ItemRel, ItemRel>(RelItems[2], RelItems[5]),
            new Tuple<ItemRel, ItemRel>(RelItems[3], RelItems[6]),
            new Tuple<ItemRel, ItemRel>(RelItems[4], RelItems[7]),
        };

        private void InitializeRelKSfromFile()
        {
            var needConstruct = false;
            //Initialize or Load KnowledgeSpace
            if (!File.Exists(KsRelFilePath))
            {
                needConstruct = true;
                loadedRelKs = new KnowledgeSpaceRel(RelItems, RelDependencies);
                File.WriteAllText(KsRelFilePath, JsonUtility.ToJson(loadedRelKs, true));
                relInitialPlay = true;
                Debug.LogWarning("No KS file detected, ceating a new one at: " + KsRelFilePath);
            }
            else
            {
                loadedRelKs = KnowledgeSpaceRel.CreateFromJSON(File.ReadAllText(KsRelFilePath));
                Debug.Log("load RelKS success");
            }
            if (needConstruct)
            {
                foreach (RelKnowledgeState ksState in loadedRelKs.LearningSpace)
                {
                    ksState.UpdateStateParameters();
                }
                File.WriteAllText(KsRelFilePath, JsonUtility.ToJson(loadedRelKs, true));
            }

        }

        private void OnApplicationQuit()
        {
            if(GameObject.Find("GameManager"))
            {
                if(GameManager.Instance.startedTodaysWorking || GameManager.Instance.isPlayingMinigame)
                {
                    SaveCurrentData();
                }
            }
            else
            {
                LoadOrCreateDataFromFiles();
                File.WriteAllText(SavedDataFilePath,JsonUtility.ToJson(savedData1, true));
                File.WriteAllText(KsAlgFilePath, JsonUtility.ToJson(loadedAlgKs, true));
                File.WriteAllText(KsGeoFilePath, JsonUtility.ToJson(loadedGeoKs, true));
                File.WriteAllText(KsRelFilePath, JsonUtility.ToJson(loadedRelKs, true));
                Debug.Log("Data forced saved successfully!");
            }
        }
    }
    [Serializable]
    public class SavedData
    {
        public int numberOfDay;
        public int gold;
        public int currentSkin;
        public int currentShopkeeperSkin;
        public int currentWitchSkin;
        public int currentRuneSkin;
        public List<int> unlockedSkins;
        public List<int> unlockedShopkeeperSkins;
        public List<int> unlockedWitchSkins;
        public List<int> unlockedRuneSkins;
        public SavedData(int day=0, int money=0,int currentSkin=0, int currentShopkeeperSkin=0, int currentWitchSkin=0, int currentRuneSkin=0, List<int> unlockedSkins=null, List<int> unlockedShopkeeperSkins=null, List<int> unlockedWitchSkins=null, List<int> unlockedRuneSkins=null)
        {
            numberOfDay=day;
            gold=money;
            this.unlockedSkins = unlockedSkins;
            this.currentSkin=currentSkin;
            this.currentShopkeeperSkin=currentShopkeeperSkin;
            this.currentWitchSkin=currentWitchSkin;
            this.currentRuneSkin=currentRuneSkin;
            this.unlockedShopkeeperSkins = unlockedShopkeeperSkins;
            this.unlockedWitchSkins = unlockedWitchSkins;
            this.unlockedRuneSkins = unlockedRuneSkins;
        } 
        public static SavedData CreateFromJSON(string jsonString) => JsonUtility.FromJson<SavedData>(jsonString);
    }
}