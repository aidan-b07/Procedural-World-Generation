# Procedural World Generation

Terrain generated from noise in Unity, loading new chunks as you move. I built it twice: V1 was the first attempt, and V2 rebuilt it around Burst-compiled parallel jobs.

<!-- Hero screenshot: save it as docs/images/hero.png, then uncomment the next line.
![V2 terrain](docs/images/hero.png)
-->

This repo holds the code for both versions. The third-party models and textures aren't included, so a fresh clone won't look like the finished project. See [Opening the project](#opening-the-project).

## The two versions

| | [V1](V1) | [V2](V2) |
|---|---|---|
| Built | November to December 2023 | December 2023 to October 2024 |
| Chunk size | 65×65 vertices | 256×256 vertices |
| Height | Separate noise per biome | One continentalness map and a curve |
| Height calculation | Single-threaded | Burst-compiled parallel job |
| Surface | Texture built per chunk on the CPU | Shader Graph material |
| Object placement | Fixed grid | Poisson-disk sampling prototype |
| Grass | None | GPU-instanced prototype |

V2's saved scene starts with an 18×18 grid: 324 chunks and about 21 million vertices.

## How V2 builds a chunk

1. A Burst job samples domain-warped fractal noise for all 65,536 vertices.
2. An editable curve turns each noise value into a height, from sea floor to mountains.
3. UVs and normals are calculated on background threads.
4. The finished data is applied to the mesh on the main thread.

## Where to look

| Code | What it does |
|---|---|
| [FastNoiseLiteParallel.cs](V2/Assets/Scripts/Libs/FastNoiseLiteParallel.cs) | The noise, ported to a Burst job |
| [TerrainHandler.cs](V2/Assets/Scripts/World/TerrainHandler.cs) | Noise settings and height curves |
| [Chunk.cs](V2/Assets/Scripts/World/Chunk.cs) | Builds one chunk, start to finish |
| [WorldRenderer.cs](V2/Assets/Scripts/Player/WorldRenderer.cs) | Loads chunks around the player |
| [GrassManager.cs](V2/Assets/Scripts/Player/Virtual%20World/GrassManager.cs) and [GrassChunk.cs](V2/Assets/Scripts/World/GrassChunk.cs) | Grass placement, culling and instancing |
| [PoissonDiskSampling.cs](V2/Assets/Scripts/World/PoissonDiskSampling.cs) | Spaces out trees and other objects |
| [Terrain.shadergraph](V2/Assets/Shaders/Chunk/Terrain.shadergraph) | Terrain surface shader |
| [BiomeMap.cs](V1/Assets/Scripts/BiomeMap.cs) | V1's cellular biome map |

## Early biome maps

These are debug images from V2's biome work. The left one shows the regions, and the right one shows the distance values used to find their edges.

| Regions | Distance values |
|---|---|
| ![Grey cells, each one a biome region](docs/images/biome.png) | ![Cell edges shown as light lines on dark cells](docs/images/blend-0.png) |

## Opening the project

Both versions were made in **Unity 2022.3.10f1**. Open `V1` or `V2` as its own project, then open `Assets/Scenes/SampleScene`. V2 uses the Universal Render Pipeline.

Some materials, models and water will be missing. They came from packs and textures that can't be redistributed here:

- Low Poly Tree Pack (Broken Vector)
- Free Low Poly Desert Pack
- Stylized foliages pack
- Tree Pack Vol. 1
- Tree9
- URP Tree Collection Pack
- Yughues Free Bushes 2018
- Stylized Water Shader
- Ground, rock, sand, grass and snow textures

The scripts don't include biome object prefabs, because those were built from the packs above. The grass also needs [Blender](https://www.blender.org/) installed so Unity can import its `.blend` models.

## Known limitations

This is a personal project shared as it was left, and I haven't tidied the code.

- Chunks load as you move, but old ones aren't unloaded.
- The main thread waits for each chunk's height job.
- Biomes, trees and grass aren't active in V2's final scene.
- Erosion noise exists in V2 but doesn't affect the terrain.
- V2 imports some editor-only code, so it's meant to be run in the Unity editor.

I'll absolutely come back to this one day. It was one of my favourite projects to work on, and it taught me so much.

## Credits

Noise is based on [FastNoiseLite](https://github.com/Auburn/FastNoiseLite) by Jordan Peck, used under the MIT License. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
