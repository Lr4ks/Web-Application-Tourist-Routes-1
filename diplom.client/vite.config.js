import { fileURLToPath, URL } from 'node:url'; // Исправлено здесь
import path from 'path';
import { defineConfig } from 'vite';
import plugin from '@vitejs/plugin-react';
import fs from 'fs';
import trail from 'path'; // Исправлено на 'path'
import child_process from 'child_process';
import { env } from 'process';

const baseFolder =
    env.APPDATA !== undefined && env.APPDATA !== ''
        ? `${env.APPDATA}/ASP.NET/https`
        : `${env.HOME}/.aspnet/https`;

const certificateName = "diplom.client";
const certFilePath = path.join(baseFolder, `${certificateName}.pem`); // Исправлено на 'path.join'
const keyFilePath = path.join(baseFolder, `${certificateName}.key`); // Исправлено на 'path.join'

if (!fs.existsSync(certFilePath) || !fs.existsSync(keyFilePath)) {
    if (0 !== child_process.spawnSync('dotnet', [
        'dev-certs',
        'https',
        '--export-path', // Исправлено на '--export-path'
        certFilePath,
        '--format',
        'Pem',
        '--no-password',
    ], { stdio: 'inherit', }).status) {
        throw new Error("Could not create certificate.");
    }
}

const target = env.ASPNETCORE_HTTPS_PORT ? `https://localhost:${env.ASPNETCORE_HTTPS_PORT}` :
    env.ASPNETCORE_URLS ? env.ASPNETCORE_URLS.split(';')[0] : 'https://localhost:7004';

// https://vitejs.dev/config/
export default defineConfig({
    plugins: [plugin()],
    resolve: {
        alias: {
            '@': fileURLToPath(new URL('./src', import.meta.url)) // Исправлено здесь
        }
    },
    server: {
        proxy: {
            '^/api': {
                target: 'https://localhost:7004',
                changeOrigin: true,
                secure: false
            }
        },
        port: 5173,
        https: {
            key: fs.readFileSync(keyFilePath), // Исправлено на 'keyFilePath'
            cert: fs.readFileSync(certFilePath), // Исправлено на 'certFilePath'
        }
    }
});