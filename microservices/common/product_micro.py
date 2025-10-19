from flask import Flask, request, jsonify
from pymongo import MongoClient
from bson import ObjectId
import os

app = Flask(__name__)

# MongoDB connection
MONGO_HOST = os.getenv('MONGO_HOST', 'localhost')
MONGO_PORT = int(os.getenv('MONGO_PORT', '27017'))
client = MongoClient(f'mongodb://{MONGO_HOST}:{MONGO_PORT}/')
db = client['productdb']
products_collection = db['products']

@app.route('/health', methods=['GET'])
def health():
    return jsonify({"status": "healthy", "service": "ProductMicro"}), 200

@app.route('/products', methods=['GET'])
def get_products():
    products = []
    for product in products_collection.find():
        product['_id'] = str(product['_id'])
        products.append(product)
    return jsonify(products), 200

@app.route('/products/<product_id>', methods=['GET'])
def get_product(product_id):
    try:
        product = products_collection.find_one({'_id': ObjectId(product_id)})
        if product:
            product['_id'] = str(product['_id'])
            return jsonify(product), 200
        return jsonify({"error": "Product not found"}), 404
    except Exception as e:
        return jsonify({"error": str(e)}), 400

@app.route('/products', methods=['POST'])
def create_product():
    data = request.json
    if not data or 'name' not in data or 'price' not in data:
        return jsonify({"error": "Name and price are required"}), 400
    
    product = {
        "name": data['name'],
        "price": data['price'],
        "description": data.get('description', ''),
        "stock": data.get('stock', 0)
    }
    result = products_collection.insert_one(product)
    product['_id'] = str(result.inserted_id)
    return jsonify(product), 201

@app.route('/products/<product_id>', methods=['PUT'])
def update_product(product_id):
    try:
        data = request.json
        update_data = {}
        if 'name' in data:
            update_data['name'] = data['name']
        if 'price' in data:
            update_data['price'] = data['price']
        if 'description' in data:
            update_data['description'] = data['description']
        if 'stock' in data:
            update_data['stock'] = data['stock']
        
        result = products_collection.update_one(
            {'_id': ObjectId(product_id)},
            {'$set': update_data}
        )
        
        if result.matched_count:
            product = products_collection.find_one({'_id': ObjectId(product_id)})
            product['_id'] = str(product['_id'])
            return jsonify(product), 200
        return jsonify({"error": "Product not found"}), 404
    except Exception as e:
        return jsonify({"error": str(e)}), 400

@app.route('/products/<product_id>', methods=['DELETE'])
def delete_product(product_id):
    try:
        result = products_collection.delete_one({'_id': ObjectId(product_id)})
        if result.deleted_count:
            return jsonify({"message": "Product deleted successfully"}), 200
        return jsonify({"error": "Product not found"}), 404
    except Exception as e:
        return jsonify({"error": str(e)}), 400

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=5001, debug=True)
