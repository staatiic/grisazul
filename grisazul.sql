-- =====================================================
-- SISTEMA DE PEDIDOS Y CATÁLOGO DE PRODUCTOS 
-- =====================================================

-- =====================================================
-- 1. TABLA USUARIO
-- =====================================================
CREATE TABLE Usuario (
    id_usuario SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    apellido VARCHAR(100) NOT NULL,
    correo VARCHAR(150) NOT NULL UNIQUE,
    contraseña VARCHAR(255) NOT NULL,
    telefono VARCHAR(15),
    rol VARCHAR(20) CHECK (rol IN ('Administrador', 'Cliente')) DEFAULT 'Cliente',
    estado BOOLEAN DEFAULT TRUE
);

-- =====================================================
-- 2. TABLA DIRECCION
-- =====================================================
CREATE TABLE Direccion (
    id_direccion SERIAL PRIMARY KEY,
    id_usuario INT NOT NULL,
    calle VARCHAR(100) NOT NULL,
    numero VARCHAR(10) NOT NULL,
    colonia VARCHAR(100),
    codigo_postal VARCHAR(10),
    ciudad VARCHAR(100) NOT NULL,
    estado VARCHAR(100) NOT NULL,
    pais VARCHAR(100) NOT NULL,
    tipo_direccion VARCHAR(20) CHECK (tipo_direccion IN ('envio', 'facturacion', 'principal')) DEFAULT 'envio',
    es_default BOOLEAN DEFAULT FALSE,
    FOREIGN KEY (id_usuario) REFERENCES Usuario(id_usuario)
);

-- =====================================================
-- 3. TABLA CATEGORIA
-- =====================================================
CREATE TABLE Categoria (
    id_categoria SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    descripcion TEXT,
    id_categoria_padre INT,
    FOREIGN KEY (id_categoria_padre) REFERENCES Categoria(id_categoria)
);

-- =====================================================
-- 4. TABLA PRODUCTO
-- =====================================================
CREATE TABLE Producto (
    id_producto SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    descripcion TEXT,
    precio DECIMAL(10,2) NOT NULL,
    stock INT DEFAULT 0,
    imagen_url VARCHAR(255),
    fecha_registro TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    id_admin INT,
    id_categoria INT,
    FOREIGN KEY (id_admin) REFERENCES Usuario(id_usuario),
    FOREIGN KEY (id_categoria) REFERENCES Categoria(id_categoria)
);

-- =====================================================
-- 5. TABLA METODO_PAGO
-- =====================================================
CREATE TABLE Metodo_Pago (
    id_metodo SERIAL PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    descripcion VARCHAR(255)
);

-- Insertamos métodos de pago base
INSERT INTO Metodo_Pago (nombre, descripcion) VALUES
('PayPal', 'Pago digital mediante cuenta PayPal'),
('SPEI', 'Transferencia bancaria interbancaria'),
('Tarjeta', 'Pago con tarjeta de crédito o débito'),
('Efectivo', 'Pago físico en punto de venta');

-- =====================================================
-- 6. TABLA PEDIDO
-- =====================================================
CREATE TABLE Pedido (
    id_pedido SERIAL PRIMARY KEY,
    id_cliente INT NOT NULL,
    fecha_pedido TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    estado VARCHAR(20) CHECK (estado IN ('pendiente','confirmado','en proceso','entregado','cancelado')) DEFAULT 'pendiente',
    total DECIMAL(10,2) DEFAULT 0,
    id_metodo INT NOT NULL,
    id_direccion_envio INT,
    id_direccion_facturacion INT,
    FOREIGN KEY (id_cliente) REFERENCES Usuario(id_usuario),
    FOREIGN KEY (id_metodo) REFERENCES Metodo_Pago(id_metodo),
    FOREIGN KEY (id_direccion_envio) REFERENCES Direccion(id_direccion),
    FOREIGN KEY (id_direccion_facturacion) REFERENCES Direccion(id_direccion)
);

-- =====================================================
-- 7. TABLA DETALLE_PEDIDO
-- =====================================================
CREATE TABLE Detalle_Pedido (
    id_detalle SERIAL PRIMARY KEY,
    id_pedido INT NOT NULL,
    id_producto INT NOT NULL,
    cantidad INT NOT NULL,
    subtotal DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (id_pedido) REFERENCES Pedido(id_pedido) ON DELETE CASCADE,
    FOREIGN KEY (id_producto) REFERENCES Producto(id_producto)
);

-- =====================================================
-- 8. TABLA CARRITO
-- =====================================================
CREATE TABLE Carrito (
    id_carrito SERIAL PRIMARY KEY,
    id_usuario INT,
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    fecha_ultima_actualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_usuario) REFERENCES Usuario(id_usuario)
);

-- =====================================================
-- 9. TABLA ITEM_CARRITO
-- =====================================================
CREATE TABLE Item_Carrito (
    id_item_carrito SERIAL PRIMARY KEY,
    id_carrito INT NOT NULL,
    id_producto INT NOT NULL,
    cantidad INT NOT NULL,
    precio_unitario_al_momento DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (id_carrito) REFERENCES Carrito(id_carrito) ON DELETE CASCADE,
    FOREIGN KEY (id_producto) REFERENCES Producto(id_producto)
);

-- =====================================================
-- 10. TABLA PAGO
-- =====================================================
CREATE TABLE Pago (
    id_pago SERIAL PRIMARY KEY,
    id_pedido INT NOT NULL,
    id_metodo INT NOT NULL,
    monto DECIMAL(10,2) NOT NULL,
    fecha_pago TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    estado_pago VARCHAR(20) CHECK (estado_pago IN ('pendiente','confirmado','fallido')) DEFAULT 'pendiente',
    referencia_transaccion VARCHAR(255),
    comprobante_url VARCHAR(255),
    FOREIGN KEY (id_pedido) REFERENCES Pedido(id_pedido),
    FOREIGN KEY (id_metodo) REFERENCES Metodo_Pago(id_metodo)
);

-- =====================================================
-- 11. TABLA FACTURA
-- =====================================================
CREATE TABLE Factura (
    id_factura SERIAL PRIMARY KEY,
    id_pago INT NOT NULL,
    fecha_emision TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    archivo_pdf VARCHAR(255),
    rfc VARCHAR(13),
    FOREIGN KEY (id_pago) REFERENCES Pago(id_pago)
);
