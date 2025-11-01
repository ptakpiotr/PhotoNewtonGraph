# PhotoNewtonGraph

## Table of contents

- [General info](#general-info)
- [Technologies](#technologies)
- [Examples](#examples)

## General info

App for performing simple (derivation) operations on mathematical expressions by using OCR & Newton API.
<br />
This project allows to derive simple mathematical expressions that are handwritten and draw their graphs.
Distributed .NET apps communicate via Dapr that is run as sidecar for each of the components (as shown on the graph itself). Solution is orchestrated via Aspire.

## Technologies

- Aspire
- Dapr
- ASP.NET 9
- Minio
- OpenCV 
- Azure AI Vision (Image analysis)
- PythonNet

## Examples

Aspire resources graph:
![Graph](./images/graph.png)

Scalar docs for drawer API:
![Scalar](./images/scalar.png)