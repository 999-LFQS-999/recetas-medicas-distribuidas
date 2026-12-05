const express = require('express');
const { graphqlHTTP } = require('express-graphql');
const { buildSchema } = require('graphql');
const mysql = require('mysql2/promise');
const cors = require('cors');

const app = express();
app.use(cors());

const PORT = Number(process.env.PORT || 4000);

const dbConfig = {
    host: process.env.DB_HOST || '127.0.0.1',
    user: process.env.DB_USER || 'root',
    password: process.env.DB_PASSWORD || '',
    database: process.env.DB_NAME || 'db_recetas',
    port: Number(process.env.DB_PORT || 3306)
};

const schema = buildSchema(`
    type Receta {
        id: ID!
        codigo_unico: String!
        ci_paciente: String!
        nombre_paciente: String!
        fecha: String!
        diagnostico: String!
        medicamentos: String!
        estado: String!
    }

    type Query {
        consultarReceta(codigo_unico: String!, ci_paciente: String): Receta
        recetasPorCI(ci_paciente: String!): [Receta]
        listarRecetas: [Receta]
    }
`);

function formatReceta(r) {
    return {
        ...r,
        fecha: r.fecha instanceof Date ? r.fecha.toISOString().split('T')[0] : String(r.fecha)
    };
}

const root = {
    consultarReceta: async ({ codigo_unico, ci_paciente }) => {
        const connection = await mysql.createConnection(dbConfig);
        try {
            let sql = 'SELECT * FROM recetas WHERE codigo_unico = ?';
            const params = [codigo_unico];

            if (ci_paciente && ci_paciente.trim() !== '') {
                sql += ' AND ci_paciente = ?';
                params.push(ci_paciente.trim());
            }

            const [rows] = await connection.execute(sql, params);
            if (rows.length === 0) {
                return null;
            }
            return formatReceta(rows[0]);
        } finally {
            await connection.end();
        }
    },
    recetasPorCI: async ({ ci_paciente }) => {
        const connection = await mysql.createConnection(dbConfig);
        try {
            const [rows] = await connection.execute(
                'SELECT * FROM recetas WHERE ci_paciente = ? ORDER BY id DESC',
                [ci_paciente]
            );
            return rows.map(formatReceta);
        } finally {
            await connection.end();
        }
    },
    listarRecetas: async () => {
        const connection = await mysql.createConnection(dbConfig);
        try {
            const [rows] = await connection.execute('SELECT * FROM recetas ORDER BY id DESC');
            return rows.map(formatReceta);
        } finally {
            await connection.end();
        }
    }
};

app.use('/graphql', graphqlHTTP({
    schema: schema,
    rootValue: root,
    graphiql: true,
    customFormatErrorFn: (err) => ({ message: err.message })
}));

app.listen(PORT, () => {
    console.log(`Servidor GraphQL de Recetas Medicas corriendo en http://localhost:${PORT}/graphql`);
});
