# RimWorld 1.7

Apex Mechanoids Proxy adds the Proxy, a humanoid mechanoid that serves a mechanitor as its right
hand and neural proxy. Start with one in the scenario The Proxy Protocol, or gestate one after the
proxy protocol research; several Proxies on one mechanitor weaken each other. It uses any humanlike weapon, copies its
master's skills while near them, swaps places with them, and grows through a visual novel story
into one of three final builds.

Version-specific definitions, patches, assemblies and sources live in `1.7/`. Textures, sounds,
portraits, voice lines and translations shared across versions live in `Common/`.

## Requirements

- Harmony
- Biotech
- RimNovel Framework (dialogue window, story graph, ambient comments)

Optional: Apex Mechanoids. When active, its Apex Mechtech research comes before the Proxy research.

Not supported: Combat Extended. It widens every mechanitor's command range to 43.9 cells, so the
Proxy keeps its master's full skills much further away and the Hive path's wider range adds nothing.

## Building

`1.7/Source/ApexMechanoidsProxy/ApexMechanoidsProxy.csproj` writes `ApexMechanoidsProxy.dll` to
`1.7/Assemblies/`. Build it with the .NET 10 SDK; game references and Harmony come from NuGet:

```powershell
dotnet build 1.7/Source/ApexMechanoidsProxy.slnx -c Release
```

## Gameplay tests

The `Tests/` tree holds gameplay scenarios in `.rwtest` format, planned in `TESTPLAN.md`. The
release archive contains only game files; source and test files stay in the repository.

## Design

[Apex Mechanoids Proxy protocol](https://docs.google.com/document/d/1RB3QMTa7J8KNSDuXB_CXSkhZwuKD-7tC_S9A4zBLuAM/edit?tab=t.0)
contains the shared design. The work plan derived from it is `docs/PLAN.md`.
