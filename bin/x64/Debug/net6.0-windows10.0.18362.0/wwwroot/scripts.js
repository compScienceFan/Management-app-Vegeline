async function fetchAuthToken(url) {
    let token = await fetch(url)
        .then(response => {
            return response.headers.get("WWW-Authenticate");
        })
        .catch(function (error) {
            console.log(error);
            return "";
        });

    return token;
}