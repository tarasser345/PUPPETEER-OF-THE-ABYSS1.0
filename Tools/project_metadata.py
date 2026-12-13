from pathlib import Path
import hashlib
root=Path(__file__).resolve().parents[1]
assets=root/'Assets'
def guid(path):return hashlib.md5(str(path.relative_to(root)).replace('\\','/').encode()).hexdigest()
scene=assets/'Scenes/Theatre.unity'
game=assets/'Scripts/Game.cs'
balance=assets/'Scripts/Balance.cs'
scene.write_text('''%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!1 &100001
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 100002}
  - component: {fileID: 100003}
  m_Layer: 0
  m_Name: Theatre
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &100002
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 100001}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_RootOrder: 0
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!114 &100003
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 100001}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: '''+guid(game)+''', type: 3}
  m_Name:
  m_EditorClassIdentifier:
''')
asset=assets/'Resources/Balance.asset'
asset.write_text('''%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!114 &11400000
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 0}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: '''+guid(balance)+''', type: 3}
  m_Name: Balance
  m_EditorClassIdentifier:
  health: 5
  ammo: 3
  heals: 3
  damage: 10
  strongHealth: 70
  weakHealth: 30
  speed: 285
  gravity: 1560
  jump: 660
  stamina: 100
  dashCost: 30
  dashDuration: 0.23
  dashSpeed: 850
  staminaRegen: 35
  shootCast: 0.38
  healCast: 0.8
  meleeCooldown: 0.31
  comboWindow: 0.75
  iFrames: 0.7
  wallLimit: 2
  bossStagger: 75
  bossHealth: 910000002c010000540100001301000072010000a4010000c201000030020000
  upgradePrices: 2d000000370000003c000000410000004b00000037000000370000005a000000
''')
(root/'ProjectSettings/EditorBuildSettings.asset').write_text('''%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!1045 &1
EditorBuildSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 2
  m_Scenes:
  - enabled: 1
    path: Assets/Scenes/Theatre.unity
    guid: '''+guid(scene)+'''
  m_configObjects: {}
''')
for p in sorted(assets.rglob('*')):
 if p.suffix=='.meta':continue
 m=Path(str(p)+'.meta')
 if m.exists():continue
 prefix='fileFormatVersion: 2\nguid: '+guid(p)+'\n'
 if p.is_dir():extra='folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
 elif p.suffix=='.cs':extra='MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
 elif p.suffix=='.asset':extra='NativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 11400000\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
 elif p.suffix=='.png':extra='TextureImporter:\n  serializedVersion: 12\n  mipmaps:\n    enableMipMap: 0\n  isReadable: 0\n  textureType: 0\n  alphaIsTransparency: 1\n  textureSettings:\n    serializedVersion: 2\n    filterMode: 1\n    aniso: 1\n    mipBias: 0\n    wrapU: 1\n    wrapV: 1\n    wrapW: 1\n  maxTextureSize: 2048\n  textureCompression: 1\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
 elif p.suffix=='.wav':extra='AudioImporter:\n  serializedVersion: 7\n  defaultSettings:\n    loadType: 0\n    sampleRateSetting: 0\n    sampleRateOverride: 44100\n    compressionFormat: 1\n    quality: 0.75\n    conversionMode: 0\n  forceToMono: 1\n  normalize: 1\n  preloadAudioData: 1\n  loadInBackground: 0\n  ambisonic: 0\n  3D: 0\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
 else:extra='DefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
 if p.suffix=='.ttf':extra='TrueTypeFontImporter:\n  serializedVersion: 4\n  fontSize: 16\n  forceTextureCase: -2\n  characterSpacing: 0\n  characterPadding: 1\n  includeFontData: 1\n  fontNames: []\n  fallbackFontReferences: []\n  customCharacters: \n  fontRenderingMode: 0\n  ascentCalculationMode: 1\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
 m.write_text("\n".join(line.rstrip() for line in (prefix+extra).splitlines())+"\n")
