import numpy as np
import matplotlib.pyplot as plt
import re
import io
import os
import boto3
import json
import logging

MINIO_URL = os.getenv("MINIO_URL")
MINIO_ACCESS_KEY = os.getenv("MINIO_ACCESS_KEY")
MINIO_SECRET_ACCESS_KEY = os.getenv("MINIO_SECRET_ACCESS_KEY")
MINIO_BUCKET_NAME = os.getenv("MINIO_BUCKET_NAME")

def str_to_numpy_func(expr: str):
    expr = expr.replace("^", "**") 
    
    math_functions = ["sin", "cos", "tan", "exp", "log", "sqrt"]
    for func in math_functions:
        expr = re.sub(rf'\b{func}\b', f'np.{func}', expr)
    
    def func(x):
        return eval(expr, {"np": np, "x": x})
    
    return func

def create_graph_from_expression(expr: str, file_name: str):
    y = str_to_numpy_func(expr)
    x = np.linspace(-100, 100)
    
    plt.plot(x, y(x))
    plt.title("Your plot")
    
    return save_image_to_s3(plt, file_name)
    
def save_image_to_s3(plot : plt, file_name: str):
    with io.BytesIO() as img_io:
        plot.savefig(img_io, format='png')
        plot.close()
        img_io.seek(0)

        s3 = boto3.client("s3",
            endpoint_url=MINIO_URL,
            aws_access_key_id=MINIO_ACCESS_KEY,
            aws_secret_access_key=MINIO_SECRET_ACCESS_KEY,
            config=boto3.session.Config(signature_version='s3v4'))

        plot_name = file_name
        s3.upload_fileobj(img_io, MINIO_BUCKET_NAME, plot_name, ExtraArgs={"ContentType": "image/png"})
        
        return plot_name