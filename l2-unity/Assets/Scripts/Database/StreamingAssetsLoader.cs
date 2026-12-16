using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public static class StreamingAssetsLoader
{
    private const string CacheFolder = "L2MetaCache";
    private const string MarkerFile = ".complete";

    private static readonly string[] Files =
    {
        "ActionName_Classic-eu.txt",
        "AnimTween.txt",
        "AnimationCombo_Classic.txt",
        "Armorgrp_Classic.txt",
        "Armorgrp_interlude.txt",
        "EnterEventgrp.txt",
        "EtcItemgrp_Classic.txt",
        "EtcItemgrp_interlude.txt",
        "ItemName_Classic-eu.txt",
        "ItemStatData_Classic.txt",
        "Itemname-e_interlude.txt",
        "L2ActorLightLUT.csv",
        "L2CelestialLUT.csv",
        "L2CloudLUT.csv",
        "L2DayNightLUT.csv",
        "L2HazeLUT.csv",
        "L2TerrainIntensityGrid.bin",
        "L2TerrainIntensityGrid_16_24.bin",
        "L2TerrainIntensityGrid_16_24_stored.bin",
        "L2TerrainIntensityGrid_16_25.bin",
        "L2TerrainIntensityGrid_16_25_client.bin",
        "L2TerrainIntensityGrid_16_25_stored.bin",
        "L2TerrainIntensityGrid_stored.bin",
        "L2TerrainIntensityLUT.csv",
        "L2WorldAmbientLUT.csv",
        "MobSkillAnimgrp_Interlude.txt",
        "NpcName_Classic-eu.txt",
        "Npc_deco_effects.csv",
        "Npcgrp_Classic.txt",
        "PawnAnimData.txt",
        "Questname-e_interlude.txt",
        "Questname-r_interlude.txt",
        "Recipe-c_interlude.txt",
        "SkillName_Classic-eu.txt",
        "Skillgrp_Classic.txt",
        "Skillname_interlude-e.txt",
        "SysString_Classic-eu.txt",
        "SystemMsg_Classic-eu.txt",
        "TimeEnv0.int",
        "Weapongrp_Classic.txt",
        "Weapongrp_interlude.txt",
        "chargrp.txt",
        "logongrp.txt",
        "weapon_shot.int"
    };

    public static string GetPath(string relativePath)
    {
        if (Application.platform == RuntimePlatform.Android)
            return Path.Combine(
                Application.persistentDataPath,
                CacheFolder,
                relativePath);

        return Path.Combine(Application.streamingAssetsPath, "Data/Meta", relativePath);
    }

    public static IEnumerator Prepare(Action<bool> completed)
    {
        if (Application.platform != RuntimePlatform.Android)
        {
            completed?.Invoke(true);
            yield break;
        }

        string cachePath = Path.Combine(
            Application.persistentDataPath,
            CacheFolder);

        string markerPath = Path.Combine(cachePath, MarkerFile);

        if (File.Exists(markerPath))
        {
            bool cacheValid = true;

            for (int i = 0; i < Files.Length; i++)
            {
                string cachedFile = Path.Combine(cachePath, Files[i]);

                if (!File.Exists(cachedFile))
                {
                    cacheValid = false;
                    Debug.LogWarning("[DATA] Falta archivo en caché: " + Files[i]);
                    break;
                }
            }

            if (cacheValid)
            {
                Debug.Log("[DATA] Caché completa: " + Files.Length + " archivos.");
                completed?.Invoke(true);
                yield break;
            }

            File.Delete(markerPath);
            Debug.LogWarning("[DATA] Caché incompleta. Se volverán a copiar los archivos.");
        }

        Directory.CreateDirectory(cachePath);

        string basePath = Application.streamingAssetsPath.TrimEnd('/') + "/Data/Meta/";

        for (int i = 0; i < Files.Length; i++)
        {
            string fileName = Files[i];
            string sourcePath = basePath + UnityWebRequest.EscapeURL(fileName);
            string destinationPath = Path.Combine(cachePath, fileName);

            Debug.Log("[DATA] Copiando " + (i + 1) + "/" + Files.Length + ": " + fileName);

            using (UnityWebRequest request = UnityWebRequest.Get(sourcePath))
            {
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError("[DATA] Error leyendo " + fileName + ": " + request.error);
                    if (File.Exists(markerPath))
                        File.Delete(markerPath);

                    completed?.Invoke(false);
                    yield break;
                }

                try
                {
                    File.WriteAllBytes(destinationPath, request.downloadHandler.data);
                }
                catch (Exception ex)
                {
                    Debug.LogError("[DATA] Error guardando " + fileName + ": " + ex);
                    if (File.Exists(markerPath))
                        File.Delete(markerPath);

                    completed?.Invoke(false);
                    yield break;
                }
            }
        }

        try
        {
            File.WriteAllText(markerPath, "1");
        }
        catch (Exception ex)
        {
            Debug.LogError("[DATA] No se pudo guardar el marcador: " + ex);
            completed?.Invoke(false);
            yield break;
        }

        Debug.Log("[DATA] Preparación de archivos completada: " + Files.Length + " archivos.");
        completed?.Invoke(true);
    }
}
