// Shows above Swagger UI who is signed in with a button to sign in or out
const bar = document.createElement('div');
bar.className = "swagger-ui";
bar.style.cssText = "display: flex; justify-content: flex-end; align-items: center; gap: 16px; padding: 10px 20px";
document.body.prepend(bar);

function signin(){
    location.href = "/api/auth/login?returnUrl=/swagger/index.html";
}

// A real form, because the browser itself has to go to Microsoft to sign out there.
function singout(){
    const form = document.createElement('form');
    form.method = "post";
    form.action = "/api/auth/logout?returnUrl=/swagger/index.html";
    document.body.append(form);
    form.submit();
}

async function showSession() {
    const response = await fetch("/api/me", {cache: "no-store"});
    const user = response.ok ? await response.json() : null;
    
    const text = document.createElement("p");
    text.style.margin = "0";
    text.textContent = user ? `Signed in as ${user.name} (${user.role})` : "Not signed in";
    
    const button = document.createElement("button");
    button.className = "btn execute";
    button.textContent = user ? "Sign out" : "Sign in with Microsoft";
    button.addEventListener("click", user ? singout : signin);
    
    bar.replaceChildren(text, button);
}

// The repeated call also keeps the session alive while the tab is open.
showSession();
setInterval(showSession, 5 * 60 * 1000);