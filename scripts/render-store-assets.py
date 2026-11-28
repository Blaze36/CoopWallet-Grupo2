from pathlib import Path
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / "docs" / "assets"
OUT = ROOT / "store-assets"
OUT.mkdir(exist_ok=True)
NAVY = (11, 31, 58)
TEAL = (0, 127, 123)
GOLD = (214, 169, 76)
SLATE = (91, 107, 124)
PALE = (236, 254, 255)
WHITE = (255, 255, 255)
FONT_DIR = Path("C:/Windows/Fonts")


def font(size, bold=False):
    name = "segoeuib.ttf" if bold else "segoeui.ttf"
    return ImageFont.truetype(str(FONT_DIR / name), size)


def gradient(size, start, end):
    w, h = size
    im = Image.new("RGB", size)
    px = im.load()
    for y in range(h):
        for x in range(w):
            t = (x / max(w - 1, 1) + y / max(h - 1, 1)) / 2
            px[x, y] = tuple(round(start[i] * (1 - t) + end[i] * t) for i in range(3))
    return im


def fit_contain(im, max_size):
    im = im.convert("RGB")
    im.thumbnail(max_size, Image.Resampling.LANCZOS)
    return im


# App icon: 512x512, opaque, original wallet mark.
icon = gradient((512, 512), NAVY, TEAL)
d = ImageDraw.Draw(icon)
d.rounded_rectangle((24, 24, 488, 488), radius=104, fill=None, outline=WHITE, width=2)
d.rounded_rectangle((116, 144, 394, 368), radius=54, outline=WHITE, width=28)
d.rounded_rectangle((174, 102, 340, 152), radius=24, outline=WHITE, width=24)
d.line((176, 238, 330, 238), fill=GOLD, width=28)
icon.save(OUT / "icon-512.png")

# Featured graphic: 1024x500.
featured = gradient((1024, 500), NAVY, (5, 89, 96))
d = ImageDraw.Draw(featured)
d.rounded_rectangle((44, 44, 980, 456), radius=42, outline=(255, 255, 255, 55), width=2)
d.text((72, 64), "CoopWallet", font=font(62, True), fill=WHITE)
d.text((74, 139), "Tu cooperativa, más cerca.", font=font(30), fill=(207, 250, 254))
d.text((74, 192), "Saldos · Transferencias · Préstamos", font=font(23), fill=(226, 232, 240))
d.rounded_rectangle((74, 334, 424, 410), radius=38, fill=WHITE)
d.text((116, 354), "Prototipo académico", font=font(25, True), fill=NAVY)
phone = Image.open(ASSETS / "mockup-home.png").convert("RGB")
phone = fit_contain(phone, (390, 390))
featured.paste(phone, (575, 54))
featured.save(OUT / "featured-graphic-1024x500.png")

# Phone screenshots for the store draft. They are explicitly labeled conceptual.
shots = [
    ("mockup-login.png", "01-acceso.png", "Acceso seguro", "Registro, verificación y biometría"),
    ("mockup-home.png", "02-inicio.png", "Tus cuentas", "Saldos y movimientos en un solo lugar"),
    ("mockup-transfer.png", "03-transferencias.png", "Transfiere con confianza", "OTP, límite diario y comprobante"),
    ("mockup-loans.png", "04-prestamos.png", "Simula tu préstamo", "Cuota y costo total antes de solicitar"),
    ("mockup-receipt.png", "05-comprobante.png", "Comprobante PDF", "Descarga y comparte tu constancia"),
]
for source, target, title, subtitle in shots:
    canvas = gradient((1080, 1920), (240, 249, 255), (224, 242, 241))
    d = ImageDraw.Draw(canvas)
    d.text((70, 96), "CoopWallet", font=font(42, True), fill=TEAL)
    d.text((70, 250), title, font=font(65, True), fill=NAVY)
    d.text((72, 340), subtitle, font=font(30), fill=SLATE)
    mock = Image.open(ASSETS / source).convert("RGB")
    mock = fit_contain(mock, (820, 1250))
    x = (1080 - mock.width) // 2
    y = 480 + (1250 - mock.height) // 2
    shadow = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(shadow)
    sd.rounded_rectangle((x - 18, y - 18, x + mock.width + 18, y + mock.height + 18), radius=44, fill=(15, 23, 42, 55))
    shadow = shadow.filter(ImageFilter.GaussianBlur(22))
    canvas = Image.alpha_composite(canvas.convert("RGBA"), shadow).convert("RGB")
    canvas.paste(mock, (x, y))
    d = ImageDraw.Draw(canvas)
    d.rounded_rectangle((70, 1792, 1010, 1862), radius=35, fill=WHITE)
    d.text((112, 1808), "Vista conceptual · Prototipo académico", font=font(25), fill=SLATE)
    canvas.save(OUT / target, quality=95)

print(f"Recursos de tienda creados en {OUT}")
