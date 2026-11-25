using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextureReference
{
    public Texture2D sand_texture;
    public Texture2D grass_texture;
    public Texture2D stone_texture;

    public TextureReference() {
        this.sand_texture = LoadTexture("Assets/Materials/Sand.jpg");
        this.grass_texture = LoadTexture("Assets/Materials/grass_tex.jpg");
        this.stone_texture = LoadTexture("Assets/Materials/Stone.jpg");
    }

    private Texture2D LoadTexture(string path) {
        byte[] fileData = System.IO.File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2); // Initial size doesn't matter, it will be overwritten
        bool success = texture.LoadImage(fileData); // LoadImage resizes the texture based on the image data

        return texture;

    }
}
