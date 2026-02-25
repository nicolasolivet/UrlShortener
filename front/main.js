// const url = "http://localhost:5199/getUrls";

// fetch(url)
//     .then(res => res.json())
//     .then(data => console.log(data))


const urlForm = document.getElementById('urlForm');
//const url = document.querySelector("#url").value;
//const shortUrl = document.getElementById('shortUrl'); 
const message = document.getElementById('message'); 

urlForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    
    // .then(response => response.json())
    // .then(data => console.log("Éxito:", data))
    // .catch(error => console.error("Error:", error));

	try {
        const response = await fetch("http://localhost:5199/api/v1/ShortenUrl/shorten", {
            method: "POST",
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                Url: document.getElementById("url").value
            })
            // body: JSON.stringify({ 
            //         url: "https://google.com" 
            //     })
        });
            
        const dataDB = await response.json();
        shortUrl.innerText = `Your shortened URL: ${dataDB.shortUrl}`;
        
    } catch (error) {
        console.error('Error:', error);
        alert('Something went wrong. Try again.');
    }
})  

const copyToClipboard = () => {
    
	const copiedUrl = shortUrl.innerText; 

    navigator.clipboard.writeText(copiedUrl)
		.then(() => {
			message.classList.add('show')
			setTimeout(() => {
				message.classList.remove('show')
			}, 2000);
		})
		.catch(err => {
			console.error('Error to copy', err);
		});
}

shortUrl.addEventListener('click', copyToClipboard);







/* <input type="text" value="Texto de prueba" id="miInput">
<button onclick="copiar()">Copiar contenido</button>

<script>
  function copiar() {
    const contenido = document.getElementById('miInput').value;
    
    navigator.clipboard.writeText(contenido)
      .then(() => alert("¡Copiado!"))
      .catch(err => console.error("Error", err));
  }
</script> */

// async function copiarAlPortapapeles(texto) {
//   try {
//     await navigator.clipboard.writeText(texto);
//     console.log('Texto copiado al portapapeles');
//   } catch (err) {
//     console.error('Error al copiar: ', err);
//   }
// }
