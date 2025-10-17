import sys
import base64
from PIL import Image
import ddddocr
import io
def ocr_from_file(image_path):
    
    #ocr = ddddocr.DdddOcr()
    ocr = ddddocr.DdddOcr(show_ad=False)
    ocr.set_ranges("0123456789")
    with open(image_path, "rb") as f:
        img_bytes = f.read()
    res = ocr.classification(img_bytes)
    return res

if __name__ == "__main__":
    sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf-8')
    image_path = sys.argv[1]
    result = ocr_from_file(image_path)
    print(result)
