using System;
using System.IO;
using System.Text.Json;

public class CovidConfig
{
    public string satuan_suhu { get; set; }
    public int batas_hari_demam { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }

    private const string filePath = "covid_config.json";

    public CovidConfig()
    {
        satuan_suhu = "celcius";
        batas_hari_demam = 14;
        pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini";
        pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini";
    }

    public static CovidConfig LoadConfig()
    {
        if (!File.Exists(filePath))
        {
            CovidConfig defaultConfig = new CovidConfig();
            defaultConfig.SaveConfig();
            return defaultConfig;
        }

        string jsonString = File.ReadAllText(filePath);
        CovidConfig config = JsonSerializer.Deserialize<CovidConfig>(jsonString);

        return config ?? new CovidConfig();
    }

    public void SaveConfig()
    {
        JsonSerializerOptions options = new JsonSerializerOptions()
        {
            WriteIndented = true
        };

        string jsonString = JsonSerializer.Serialize(this, options);
        File.WriteAllText(filePath, jsonString);
    }

    public void UbahSatuan()
    {
        if (satuan_suhu.ToLower() == "celcius")
        {
            satuan_suhu = "fahrenheit";
        }
        else
        {
            satuan_suhu = "celcius";
        }

        SaveConfig();
    }
}