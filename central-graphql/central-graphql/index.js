const express = require('express');
const {graphqlHTTP} = require('express-graphql')
const {buildSchema} = require('graphql');
const mysql = require('mysql2/promise');
const cors = require('cors');

const app =express();
app.use(cors());

(db_multas)
const pool = mysql.createPool({
    host: 'localhost',
    user: 'root',
    password:'',
    database:'db_multas'
});


const schema = buildSchema(`
    type Multa {
        id: ID
        codigo_unico: String
        ci_conductor: String
        nombre_conductor: String
        fecha: String
        tipo_infraccion: String
        lugar: String
        monto: Float
        estado: String
    }

    type Query {
        consultarMulta(codigo_unico: String!, ci_conductor: String!): Multa
        multasPorCI(ci_conductor: String!): [Multa]
    }
`);

const root = {
    consultarMulta: async({codigo_unico,ci_conductor})=>{
        const [rows] = await pool.query(
            'SELECT * FROM multas WHERE codigo_unico = ? AND ci_conductor = ?',
            [codigo_unico, ci_conductor]
        );
        if(rows.length === 0){
            throw new Error('La boleta no existe o no fue emitida para ese conductor.')
        }
        return rows(0);
    },
    multasPorCI:async({ci_conductores})=>{
        const [rows] = await pool.query(
            'SELECT * FROM multas WHERE ci_conductor = ?',
            [ci_conductor]
        );
        return rows;
    }
    };

    app.use('/graphql',graphqlHTTP({
        schema: schema, 
        rootValue: root,
        graphiql: true
    }));

    app.listen(4000,()=>{
       console.log('Servidor GraphQL activo en: http://localhost:4000/graphql');
    });