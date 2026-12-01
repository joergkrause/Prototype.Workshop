const TerserPlugin = require('terser-webpack-plugin');
const MiniCssExtractPlugin = require('mini-css-extract-plugin');
const CssMinimizerPlugin = require('css-minimizer-webpack-plugin');
const CopyPlugin = require('copy-webpack-plugin');
const { WebpackManifestPlugin } = require('webpack-manifest-plugin');
const path = require('path');

module.exports = {
  mode: 'production',
  devtool: false,
  entry: {
    main: [
      './src/main.js'
    ],
    // maps: [
    //   './src/maps.js',
    //   './node_modules/leaflet/dist/leaflet.css'
    // ],
    styles: [
      './src/sass/main.scss'
    ]
  },
  output: {
    path: path.resolve(__dirname, 'wwwroot/assets/dist'),
    filename: '[name].js',          // fixed names
    chunkFilename: '[name].js',     // ensure vendor/editor chunks & workers use stable names
    clean: true,
    publicPath: '/_content/Prototype.Workshop.Frontend.Shared/assets/dist/',
    chunkLoadingGlobal: 'webpackChunklbeg_shared_ui',
    iife: true,
    chunkFormat: 'array-push'
  },
  module: {
    rules: [
      { test: /\.css$/i, use: [MiniCssExtractPlugin.loader, 'css-loader'] },
      { test: /\.scss$/i, use: [MiniCssExtractPlugin.loader, 'css-loader', 'sass-loader'] },
      // Content-hashed font filenames: styles.css is cache-busted via ?v=, but font URLs
      // inside it are not — a hash in the name prevents browsers from pairing a fresh CSS
      // with a stale cached font after an icon-set update (mixed generations = blank glyphs).
      { test: /\.(ttf|woff|woff2|eot|svg)$/i, type: 'asset/resource', generator: { filename: 'fonts/[name].[contenthash:8][ext]' } },
      { test: /\.(png|jpg|jpeg|gif)$/i, type: 'asset/resource', generator: { filename: 'images/[name][ext]' } }
    ]
  },
  plugins: [
    new MiniCssExtractPlugin({
      filename: '[name].css',          // fixed css names
      chunkFilename: '[name].css'
    }),
    new WebpackManifestPlugin({
      fileName: 'asset-manifest.json',
      publicPath: '/_content/Prototype.Workshop.Frontend.Shared/assets/dist/',
      generate(seed, files, entries) {
        const assets = files.reduce((manifest, file) => {
          manifest[file.name] = file.path;
          return manifest;
        }, {});

        const entrypoints = Object.entries(entries).reduce((manifest, [entryName, entryFiles]) => {
          manifest[entryName] = {
            js: entryFiles
              .filter(file => file.endsWith('.js'))
              .map(file => assets[file] || `/_content/Prototype.Workshop.Frontend.Shared/assets/dist/${file}`),
            css: entryFiles
              .filter(file => file.endsWith('.css'))
              .map(file => assets[file] || `/_content/Prototype.Workshop.Frontend.Shared/assets/dist/${file}`)
          };
          return manifest;
        }, {});

        return { assets, entrypoints };
      }
    })
  ],
  performance: {
    maxEntrypointSize: 500 * 1024,  // Reduced from 700KB
    maxAssetSize: 500 * 1024
  }
};
