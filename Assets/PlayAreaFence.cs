using UnityEngine;

public static class PlayAreaFence
{
    public static void CreateFence()
    {
        if (GameObject.Find("Play Area Fence") != null)
            return;

        GameObject fenceParent = new GameObject("Play Area Fence");

        Material fenceMaterial = CreateFenceMaterial();

        float mainMinX = -5.15f;
        float mainMaxX = 5.15f;
        float mainMinZ = -3.65f;
        float mainMaxZ = 6.65f;
        float shopMinX = -6.95f;
        float shopMinZ = 2.05f;
        float shopMaxZ = 4.95f;
        float sinkMaxX = 6.95f;
        float sinkMinZ = -2.45f;
        float sinkMaxZ = 0.45f;
        float fenceHeight = 0.85f;
        float fenceY = fenceHeight * 0.5f;
        float fenceThickness = 0.25f;
        float mainCenterX = (mainMinX + mainMaxX) * 0.5f;

        CreateWall("Back Fence", fenceParent.transform, new Vector3(mainCenterX, fenceY, mainMaxZ), new Vector3(mainMaxX - mainMinX, fenceHeight, fenceThickness), fenceMaterial);
        CreateWall("Front Fence", fenceParent.transform, new Vector3(mainCenterX, fenceY, mainMinZ), new Vector3(mainMaxX - mainMinX, fenceHeight, fenceThickness), fenceMaterial);

        CreateWall("Left Fence Lower", fenceParent.transform, new Vector3(mainMinX, fenceY, (mainMinZ + shopMinZ) * 0.5f), new Vector3(fenceThickness, fenceHeight, shopMinZ - mainMinZ), fenceMaterial);
        CreateWall("Left Fence Upper", fenceParent.transform, new Vector3(mainMinX, fenceY, (shopMaxZ + mainMaxZ) * 0.5f), new Vector3(fenceThickness, fenceHeight, mainMaxZ - shopMaxZ), fenceMaterial);
        CreateWall("Shop Fence Front", fenceParent.transform, new Vector3((shopMinX + mainMinX) * 0.5f, fenceY, shopMinZ), new Vector3(mainMinX - shopMinX, fenceHeight, fenceThickness), fenceMaterial);
        CreateWall("Shop Fence Back", fenceParent.transform, new Vector3((shopMinX + mainMinX) * 0.5f, fenceY, shopMaxZ), new Vector3(mainMinX - shopMinX, fenceHeight, fenceThickness), fenceMaterial);
        CreateWall("Shop Fence Left", fenceParent.transform, new Vector3(shopMinX, fenceY, (shopMinZ + shopMaxZ) * 0.5f), new Vector3(fenceThickness, fenceHeight, shopMaxZ - shopMinZ), fenceMaterial);

        CreateWall("Right Fence Lower", fenceParent.transform, new Vector3(mainMaxX, fenceY, (mainMinZ + sinkMinZ) * 0.5f), new Vector3(fenceThickness, fenceHeight, sinkMinZ - mainMinZ), fenceMaterial);
        CreateWall("Right Fence Upper", fenceParent.transform, new Vector3(mainMaxX, fenceY, (sinkMaxZ + mainMaxZ) * 0.5f), new Vector3(fenceThickness, fenceHeight, mainMaxZ - sinkMaxZ), fenceMaterial);
        CreateWall("Sink Fence Front", fenceParent.transform, new Vector3((mainMaxX + sinkMaxX) * 0.5f, fenceY, sinkMinZ), new Vector3(sinkMaxX - mainMaxX, fenceHeight, fenceThickness), fenceMaterial);
        CreateWall("Sink Fence Back", fenceParent.transform, new Vector3((mainMaxX + sinkMaxX) * 0.5f, fenceY, sinkMaxZ), new Vector3(sinkMaxX - mainMaxX, fenceHeight, fenceThickness), fenceMaterial);
        CreateWall("Sink Fence Right", fenceParent.transform, new Vector3(sinkMaxX, fenceY, (sinkMinZ + sinkMaxZ) * 0.5f), new Vector3(fenceThickness, fenceHeight, sinkMaxZ - sinkMinZ), fenceMaterial);
    }

    static void CreateWall(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.SetParent(parent);
        wall.transform.position = position;
        wall.transform.localScale = scale;

        Renderer renderer = wall.GetComponent<Renderer>();
        if (material != null)
        {
            renderer.material = material;
        }
    }

    static Material CreateFenceMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        if (shader == null)
        {
            return null;
        }

        Material material = new Material(shader);
        material.color = new Color(0.42f, 0.25f, 0.12f);
        return material;
    }
}
