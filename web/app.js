const DEMO_USER = {
  email: "admin@recetas.com",
  password: "Admin123!"
};

const STORAGE_KEYS = {
  session: "recipe_session",
  recipes: "recipe_items"
};

const DEFAULT_RECIPES = [
  {
    id: "rec-1",
    title: "Pasta al Ajo",
    ingredients: "Espaguetis, ajo, aceite de oliva, perejil, sal",
    steps: "Hervir la pasta, sofreir el ajo en aceite y mezclar."
  },
  {
    id: "rec-2",
    title: "Ensalada César",
    ingredients: "Lechuga romana, crutones, queso parmesano, aderezo",
    steps: "Lavar la lechuga, agregar crutones, queso y aderezo al gusto."
  }
];

const loginSection = document.getElementById("loginSection");
const catalogSection = document.getElementById("catalogSection");
const logoutBtn = document.getElementById("logoutBtn");

const loginForm = document.getElementById("loginForm");
const loginEmail = document.getElementById("loginEmail");
const loginPassword = document.getElementById("loginPassword");
const loginError = document.getElementById("loginError");

const searchInput = document.getElementById("searchInput");
const clearSearchBtn = document.getElementById("clearSearchBtn");

const recipeForm = document.getElementById("recipeForm");
const formTitle = document.getElementById("formTitle");
const recipeId = document.getElementById("recipeId");
const recipeTitle = document.getElementById("recipeTitle");
const recipeIngredients = document.getElementById("recipeIngredients");
const recipeSteps = document.getElementById("recipeSteps");
const recipeError = document.getElementById("recipeError");
const cancelEditBtn = document.getElementById("cancelEditBtn");

const recipesList = document.getElementById("recipesList");
const emptyState = document.getElementById("emptyState");

function getRecipes() {
  const raw = localStorage.getItem(STORAGE_KEYS.recipes);
  if (!raw) {
    localStorage.setItem(STORAGE_KEYS.recipes, JSON.stringify(DEFAULT_RECIPES));
    return [...DEFAULT_RECIPES];
  }
  try {
    return JSON.parse(raw);
  } catch {
    return [...DEFAULT_RECIPES];
  }
}

function saveRecipes(items) {
  localStorage.setItem(STORAGE_KEYS.recipes, JSON.stringify(items));
}

function setAuthenticated(isAuth) {
  if (isAuth) {
    localStorage.setItem(STORAGE_KEYS.session, "true");
    loginSection.classList.add("hidden");
    catalogSection.classList.remove("hidden");
    logoutBtn.classList.remove("hidden");
    renderRecipes();
  } else {
    localStorage.removeItem(STORAGE_KEYS.session);
    loginSection.classList.remove("hidden");
    catalogSection.classList.add("hidden");
    logoutBtn.classList.add("hidden");
    loginError.textContent = "";
    loginForm.reset();
  }
}

function resetRecipeForm() {
  recipeId.value = "";
  formTitle.textContent = "Nueva receta";
  recipeError.textContent = "";
  cancelEditBtn.classList.add("hidden");
  recipeForm.reset();
}

function validateRecipe(title, ingredients, steps) {
  if (!title || !ingredients || !steps) {
    return "Todos los campos son obligatorios.";
  }
  if (title.length < 3 || title.length > 80) {
    return "El título debe tener entre 3 y 80 caracteres.";
  }
  if (ingredients.length < 5 || ingredients.length > 300) {
    return "Los ingredientes deben tener entre 5 y 300 caracteres.";
  }
  if (steps.length < 5 || steps.length > 500) {
    return "La preparación debe tener entre 5 y 500 caracteres.";
  }
  return "";
}

function renderRecipes() {
  const query = searchInput.value.trim().toLowerCase();
  const all = getRecipes();
  const filtered = query
    ? all.filter(
        (r) =>
          r.title.toLowerCase().includes(query) ||
          r.ingredients.toLowerCase().includes(query)
      )
    : all;

  recipesList.innerHTML = "";
  if (filtered.length === 0) {
    emptyState.classList.remove("hidden");
    return;
  }

  emptyState.classList.add("hidden");
  filtered.forEach((recipe) => {
    const item = document.createElement("article");
    item.className = "recipe-item";
    item.dataset.recipeId = recipe.id;

    const h3 = document.createElement("h3");
    h3.textContent = recipe.title;

    const ing = document.createElement("p");
    ing.textContent = "Ingredientes: " + recipe.ingredients;

    const stp = document.createElement("p");
    stp.textContent = "Preparación: " + recipe.steps;

    const actions = document.createElement("div");
    actions.className = "recipe-actions";

    const editBtn = document.createElement("button");
    editBtn.type = "button";
    editBtn.className = "btn btn-secondary edit-btn";
    editBtn.textContent = "Editar";
    editBtn.addEventListener("click", () => startEdit(recipe.id));

    const delBtn = document.createElement("button");
    delBtn.type = "button";
    delBtn.className = "btn btn-danger delete-btn";
    delBtn.textContent = "Eliminar";
    delBtn.addEventListener("click", () => deleteRecipe(recipe.id));

    actions.append(editBtn, delBtn);
    item.append(h3, ing, stp, actions);
    recipesList.appendChild(item);
  });
}

function startEdit(id) {
  const recipe = getRecipes().find((r) => r.id === id);
  if (!recipe) return;
  recipeId.value = recipe.id;
  recipeTitle.value = recipe.title;
  recipeIngredients.value = recipe.ingredients;
  recipeSteps.value = recipe.steps;
  formTitle.textContent = "Editar receta";
  recipeError.textContent = "";
  cancelEditBtn.classList.remove("hidden");
  recipeTitle.focus();
}

function deleteRecipe(id) {
  const updated = getRecipes().filter((r) => r.id !== id);
  saveRecipes(updated);
  if (recipeId.value === id) {
    resetRecipeForm();
  }
  renderRecipes();
}

loginForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const email = loginEmail.value.trim();
  const password = loginPassword.value;

  if (!email || !password) {
    loginError.textContent = "Ingrese su correo y contraseña.";
    return;
  }
  if (email.length > 80 || password.length > 50) {
    loginError.textContent = "Se excedió la longitud máxima permitida.";
    return;
  }
  if (email.toLowerCase() !== DEMO_USER.email || password !== DEMO_USER.password) {
    loginError.textContent = "Credenciales inválidas.";
    return;
  }

  loginError.textContent = "";
  setAuthenticated(true);
});

logoutBtn.addEventListener("click", () => {
  setAuthenticated(false);
});

recipeForm.addEventListener("submit", (e) => {
  e.preventDefault();
  const title = recipeTitle.value.trim();
  const ingredients = recipeIngredients.value.trim();
  const steps = recipeSteps.value.trim();

  const error = validateRecipe(title, ingredients, steps);
  if (error) {
    recipeError.textContent = error;
    return;
  }

  recipeError.textContent = "";
  const current = getRecipes();
  const existingId = recipeId.value;

  if (existingId) {
    const updated = current.map((r) =>
      r.id === existingId ? { ...r, title, ingredients, steps } : r
    );
    saveRecipes(updated);
  } else {
    const newRecipe = {
      id: "rec-" + Date.now(),
      title,
      ingredients,
      steps
    };
    saveRecipes([newRecipe, ...current]);
  }

  resetRecipeForm();
  renderRecipes();
});

cancelEditBtn.addEventListener("click", resetRecipeForm);
searchInput.addEventListener("input", renderRecipes);
clearSearchBtn.addEventListener("click", () => {
  searchInput.value = "";
  renderRecipes();
});

setAuthenticated(localStorage.getItem(STORAGE_KEYS.session) === "true");
