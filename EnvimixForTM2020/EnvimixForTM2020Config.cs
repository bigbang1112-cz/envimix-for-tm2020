using GbxToolAPI;

namespace EnvimixForTM2020;

public class EnvimixForTM2020Config : Config
{
    public string MapNameFormat { get; set; } = "$<{0}$> - {1}";
    public bool IncludeCarSport { get; set; } = true;
    public bool IncludeCarSnow { get; set; } = true;
    public bool IncludeCarRally { get; set; } = true;
    public bool IncludeCarDesert { get; set; } = true;
    public bool IncludeCharacterPilot { get; set; } = false;
    public bool IncludeCanyonCar { get; set; }
    public bool IncludeValleyCar { get; set; }
    public bool IncludeLagoonCar { get; set; }
    public bool IncludeStadiumCar { get; set; }
    public bool IncludeTrafficCar { get; set; }
    public bool IncludeDesertCar { get; set; }
    public bool IncludeSnowCar { get; set; }
    public bool IncludeRallyCar { get; set; }
    public bool IncludeIslandCar { get; set; }
    public bool IncludeBayCar { get; set; }
    public bool IncludeCoastCar { get; set; }
    public ValidationMode ValidationMode { get; set; } = ValidationMode.Real;
    public bool GenerateDefaultCarVariant { get; set; }
}