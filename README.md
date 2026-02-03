# Chytré termostaty – návrhový vzor

Použitý návrhový vzor: **Template Method (Šablonová metoda)**.

## Proč právě Template Method
- Vynucuje pevné pořadí kroků `Inicializace -> Vykreslení -> Uvolnění` v jediné ne-přepisovatelné metodě `Show()`.
- Umožňuje programátorům řešit pouze vzhled obrazovky přes `RenderContent()`.
- Zajišťuje, že `ReleaseHardware()` proběhne vždy, i při výjimce během renderu (pomocí `try/finally`).
