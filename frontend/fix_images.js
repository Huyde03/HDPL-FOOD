const fs = require('fs');

const newFunc = `const getImageUrl = (url) => {
  if (!url) return 'https://via.placeholder.com/300?text=No+Image';
  if (url.startsWith('http')) return url;
  if (url.includes('/images/')) return url.startsWith('/') ? \`http://localhost:5266\${url}\` : \`http://localhost:5266/\${url}\`;
  return url.startsWith('/') ? \`http://localhost:5266/images\${url}\` : \`http://localhost:5266/images/\${url}\`;
};`;

const fixGetImageUrl = (filePath) => {
    let content = fs.readFileSync(filePath, 'utf8');

    // Replace the old getImageUrl body
    const regex = /const getImageUrl = \(url\) => \{[\s\S]*?return `http:\/\/localhost:5266\$\{url\}`[^}]*\}[\s;]*/g;

    if (regex.test(content)) {
        content = content.replace(regex, newFunc + '\n');
        fs.writeFileSync(filePath, content, 'utf8');
        console.log('Fixed getImageUrl in ' + filePath);
    } else {
        console.log('Regex did not match in ' + filePath);
    }
};

fixGetImageUrl('E:/HDLP-FOOD/frontend/src/views/HomeView.vue');
fixGetImageUrl('E:/HDLP-FOOD/frontend/src/views/FoodDetailView.vue');
fixGetImageUrl('E:/HDLP-FOOD/frontend/src/views/ComboView.vue');
fixGetImageUrl('E:/HDLP-FOOD/frontend/src/views/ComboDetailView.vue');

let menuContent = fs.readFileSync('E:/HDLP-FOOD/frontend/src/views/MenuView.vue', 'utf8');
menuContent = menuContent.replace(
    /:src="'http:\/\/localhost:5266' \+ item\.imageUrl"/g,
    ':src="getImageUrl(item.imageUrl)"'
);

if (!menuContent.includes('const getImageUrl = ')) {
    menuContent = menuContent.replace(/\/\/ --- LOGIC ---/, newFunc + '\n// --- LOGIC ---');
}

fs.writeFileSync('E:/HDLP-FOOD/frontend/src/views/MenuView.vue', menuContent, 'utf8');
console.log('Fixed MenuView.vue');
