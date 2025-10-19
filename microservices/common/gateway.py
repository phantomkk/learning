from flask import Flask, request, jsonify
import requests
import os

app = Flask(__name__)

# ProductMicro connection
PRODUCT_MICRO_HOST = os.getenv('PRODUCT_MICRO_HOST', 'localhost')
PRODUCT_MICRO_PORT = os.getenv('PRODUCT_MICRO_PORT', '5001')
PRODUCT_MICRO_URL = f'http://{PRODUCT_MICRO_HOST}:{PRODUCT_MICRO_PORT}'

@app.route('/health', methods=['GET'])
def health():
    return jsonify({"status": "healthy", "service": "Gateway"}), 200

@app.route('/api/products', methods=['GET'])
def get_products():
    try:
        response = requests.get(f'{PRODUCT_MICRO_URL}/products')
        return jsonify(response.json()), response.status_code
    except Exception as e:
        return jsonify({"error": f"Failed to connect to ProductMicro: {str(e)}"}), 503

@app.route('/api/products/<product_id>', methods=['GET'])
def get_product(product_id):
    try:
        response = requests.get(f'{PRODUCT_MICRO_URL}/products/{product_id}')
        return jsonify(response.json()), response.status_code
    except Exception as e:
        return jsonify({"error": f"Failed to connect to ProductMicro: {str(e)}"}), 503

@app.route('/api/products', methods=['POST'])
def create_product():
    try:
        response = requests.post(
            f'{PRODUCT_MICRO_URL}/products',
            json=request.json
        )
        return jsonify(response.json()), response.status_code
    except Exception as e:
        return jsonify({"error": f"Failed to connect to ProductMicro: {str(e)}"}), 503

@app.route('/api/products/<product_id>', methods=['PUT'])
def update_product(product_id):
    try:
        response = requests.put(
            f'{PRODUCT_MICRO_URL}/products/{product_id}',
            json=request.json
        )
        return jsonify(response.json()), response.status_code
    except Exception as e:
        return jsonify({"error": f"Failed to connect to ProductMicro: {str(e)}"}), 503

@app.route('/api/products/<product_id>', methods=['DELETE'])
def delete_product(product_id):
    try:
        response = requests.delete(f'{PRODUCT_MICRO_URL}/products/{product_id}')
        return jsonify(response.json()), response.status_code
    except Exception as e:
        return jsonify({"error": f"Failed to connect to ProductMicro: {str(e)}"}), 503

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=5000, debug=True)
